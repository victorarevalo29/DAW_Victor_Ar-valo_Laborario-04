using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAW_Victor_Arévalo_Laborario_04.Models;

namespace DAW_Victor_Arévalo_Laborario_04.Controllers;

public class ManufacturingProcessesController : Controller
{
    private readonly AppDbContext _context;

    public ManufacturingProcessesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var processes = await _context.ManufacturingProcesses
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(processes);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var process = await _context.ManufacturingProcesses
            .Include(p => p.OrderProcesses)
            .ThenInclude(op => op.ProductionOrder)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (process == null) return NotFound();

        return View(process);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,EstimatedDurationDays")] ManufacturingProcess process)
    {
        if (ModelState.IsValid)
        {
            var exists = await _context.ManufacturingProcesses
                .AnyAsync(p => p.Name.ToLower() == process.Name.ToLower());

            if (exists)
            {
                ModelState.AddModelError("Name", "Ya existe un proceso con este nombre.");
                return View(process);
            }

            _context.Add(process);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proceso de fabricación creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(process);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var process = await _context.ManufacturingProcesses.FindAsync(id);
        if (process == null) return NotFound();

        return View(process);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,EstimatedDurationDays")] ManufacturingProcess process)
    {
        if (id != process.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var duplicate = await _context.ManufacturingProcesses
                    .AnyAsync(p => p.Name.ToLower() == process.Name.ToLower() && p.Id != id);

                if (duplicate)
                {
                    ModelState.AddModelError("Name", "Ya existe un proceso con este nombre.");
                    return View(process);
                }

                _context.Update(process);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Proceso de fabricación actualizado exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ManufacturingProcesses.Any(p => p.Id == id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(process);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var process = await _context.ManufacturingProcesses
            .Include(p => p.OrderProcesses)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (process == null) return NotFound();

        return View(process);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var process = await _context.ManufacturingProcesses.FindAsync(id);
        if (process != null)
        {
            _context.ManufacturingProcesses.Remove(process);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proceso de fabricación eliminado exitosamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
