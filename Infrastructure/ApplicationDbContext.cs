using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public DbSet<PCs> PCs { get; set; } = null!;
    public DbSet<PCComponents> PcComponents { get; set; } = null!;
    public DbSet<ComponentTypes> ComponentTypes { get; set; } = null!;
    public DbSet<Components> Components { get; set; } = null!;
    public DbSet<ComponentManufactorers> ComponentManufacturers { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //PC
        modelBuilder.Entity<PCs>()
            .HasKey(pc => pc.Id);
        //Component
        modelBuilder.Entity<Components>()
            .HasKey(p => p.Code);
        //Component type
        modelBuilder.Entity<ComponentTypes>()
            .HasKey(pt => pt.Id);
        //Component manufacturer
        modelBuilder.Entity<ComponentManufactorers>()
            .HasKey(mp => mp.Id);
        //Pc components
        modelBuilder.Entity<PCComponents>()
            .HasKey(e => new { e.PCId, e.ComponentCode });

    }
}