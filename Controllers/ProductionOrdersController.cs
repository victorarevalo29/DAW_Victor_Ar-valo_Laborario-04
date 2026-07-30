using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAW_Victor_Arévalo_Laborario_04.Models;

namespace DAW_Victor_Arévalo_Laborario_04.Controllers;

public class ProductionOrdersController : Controller
{
    private readonly AppDbContext _context;

    public ProductionOrdersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .ThenInclude(op => op.ManufacturingProcess)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .ThenInclude(op => op.ManufacturingProcess)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        return View(order);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderNumber,ProductName,Quantity,StartDate,EndDate,Status")] ProductionOrder order)
    {
        if (ModelState.IsValid)
        {
            order.CreatedAt = DateTime.Now;
            _context.Add(order);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Orden de producción creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(order);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.ProductionOrders.FindAsync(id);
        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,OrderNumber,ProductName,Quantity,StartDate,EndDate,Status,CreatedAt")] ProductionOrder order)
    {
        if (id != order.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Orden de producción actualizada exitosamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ProductionOrders.Any(o => o.Id == id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(order);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .ThenInclude(op => op.ManufacturingProcess)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _context.ProductionOrders.FindAsync(id);
        if (order != null)
        {
            _context.ProductionOrders.Remove(order);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Orden de producción eliminada exitosamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ManageProcesses(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .ThenInclude(op => op.ManufacturingProcess)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var allProcesses = await _context.ManufacturingProcesses.ToListAsync();
        var selectedIds = order.OrderProcesses.Select(op => op.ManufacturingProcessId).ToHashSet();

        var viewModel = new ManageProcessesViewModel
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            AllProcesses = allProcesses.Select(p => new ProcessCheckItem
            {
                ProcessId = p.Id,
                ProcessName = p.Name,
                IsSelected = selectedIds.Contains(p.Id),
                IsCompleted = order.OrderProcesses
                    .FirstOrDefault(op => op.ManufacturingProcessId == p.Id)?.IsCompleted ?? false
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManageProcesses(int id, ManageProcessesViewModel viewModel)
    {
        var order = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var selectedIds = viewModel.AllProcesses
            .Where(p => p.IsSelected)
            .Select(p => p.ProcessId)
            .ToHashSet();

        if (selectedIds.Count == 0)
        {
            ModelState.AddModelError("", "La orden debe tener al menos un proceso asociado.");
            var allProcesses = await _context.ManufacturingProcesses.ToListAsync();
            viewModel.AllProcesses = allProcesses.Select(p => new ProcessCheckItem
            {
                ProcessId = p.Id,
                ProcessName = p.Name,
                IsSelected = selectedIds.Contains(p.Id),
                IsCompleted = order.OrderProcesses
                    .FirstOrDefault(op => op.ManufacturingProcessId == p.Id)?.IsCompleted ?? false
            }).ToList();
            viewModel.OrderNumber = order.OrderNumber;
            return View(viewModel);
        }

        var toRemove = order.OrderProcesses
            .Where(op => !selectedIds.Contains(op.ManufacturingProcessId))
            .ToList();

        foreach (var op in toRemove)
            _context.OrderProcesses.Remove(op);

        var existingIds = order.OrderProcesses
            .Where(op => selectedIds.Contains(op.ManufacturingProcessId))
            .Select(op => op.ManufacturingProcessId)
            .ToHashSet();

        foreach (var processId in selectedIds)
        {
            if (!existingIds.Contains(processId))
            {
                order.OrderProcesses.Add(new OrderProcess
                {
                    ProductionOrderId = id,
                    ManufacturingProcessId = processId
                });
            }
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Procesos asociados exitosamente.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleProcess(int id, int processId)
    {
        var orderProcess = await _context.OrderProcesses
            .FirstOrDefaultAsync(op => op.ProductionOrderId == id && op.ManufacturingProcessId == processId);

        if (orderProcess == null) return NotFound();

        orderProcess.IsCompleted = !orderProcess.IsCompleted;
        orderProcess.CompletedDate = orderProcess.IsCompleted ? DateTime.Now : null;

        await _context.SaveChangesAsync();

        var order = await _context.ProductionOrders
            .Include(o => o.OrderProcesses)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order != null)
        {
            var total = order.OrderProcesses.Count;
            var completed = order.OrderProcesses.Count(op => op.IsCompleted);

            if (completed == total && total > 0)
                order.Status = "Completada";
            else if (completed > 0)
                order.Status = "En Proceso";
            else
                order.Status = "Pendiente";

            await _context.SaveChangesAsync();
        }

        TempData["Success"] = "Estado del proceso actualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
