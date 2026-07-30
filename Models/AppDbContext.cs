using Microsoft.EntityFrameworkCore;

namespace DAW_Victor_Arévalo_Laborario_04.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<ManufacturingProcess> ManufacturingProcesses => Set<ManufacturingProcess>();
    public DbSet<OrderProcess> OrderProcesses => Set<OrderProcess>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderProcess>()
            .HasIndex(op => new { op.ProductionOrderId, op.ManufacturingProcessId })
            .IsUnique();

        modelBuilder.Entity<OrderProcess>()
            .HasOne(op => op.ProductionOrder)
            .WithMany(o => o.OrderProcesses)
            .HasForeignKey(op => op.ProductionOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderProcess>()
            .HasOne(op => op.ManufacturingProcess)
            .WithMany(p => p.OrderProcesses)
            .HasForeignKey(op => op.ManufacturingProcessId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ManufacturingProcess>()
            .HasIndex(p => p.Name)
            .IsUnique();
    }
}
