using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<PC> PCs { get; set; } = null!;
    public DbSet<PCComponent> PCComponents { get; set; } = null!;
    public DbSet<ComponentType> ComponentTypes { get; set; } = null!;
    public DbSet<Component> Components { get; set; } = null!;
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PC
        modelBuilder.Entity<PC>(e =>
        {
            e.HasKey(pc => pc.Id);
            e.Property(pc => pc.Name).IsRequired().HasMaxLength(50);
            e.Property(pc => pc.Weight).IsRequired();
            e.Property(pc => pc.Warranty).IsRequired();
            e.Property(pc => pc.CreatedAt).IsRequired();
            e.Property(pc => pc.Stock).IsRequired();
        });

        // ComponentType
        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(ct => ct.Id);
            e.Property(ct => ct.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(ct => ct.Name).IsRequired().HasMaxLength(150);
        });

        // ComponentManufacturer
        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(cm => cm.Id);
            e.Property(cm => cm.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(cm => cm.FullName).IsRequired().HasMaxLength(300);
            e.Property(cm => cm.FoundationDate).IsRequired();
        });

        // Component
        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasColumnType("char(10)").IsRequired();
            e.Property(c => c.Name).IsRequired().HasMaxLength(300);
            e.Property(c => c.Description).HasColumnType("nvarchar(max)");

            e.HasOne(c => c.ComponentManufacturer)
                .WithMany(cm => cm.Components)
                .HasForeignKey(c => c.ComponentManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.ComponentType)
                .WithMany(ct => ct.Components)
                .HasForeignKey(c => c.ComponentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PCComponent
        modelBuilder.Entity<PCComponent>(e =>
        {
            e.HasKey(pc => new { pc.PCId, pc.ComponentCode });

            e.HasOne(pc => pc.PC)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(pc => pc.PCId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pc => pc.Component)
                .WithMany(c => c.PCComponents)
                .HasForeignKey(pc => pc.ComponentCode)
                .OnDelete(DeleteBehavior.Restrict);

            e.Property(pc => pc.Amount).IsRequired();
        });

        // data
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "Intel", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation", FoundationDate = new DateOnly(1993, 4, 5) }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Intel Core i9-13900K", Description = "High-end desktop CPU", ComponentManufacturerId = 1, ComponentTypeId = 1 },
            new Component { Code = "GPU0000001", Name = "NVIDIA RTX 4090", Description = "Flagship gaming GPU", ComponentManufacturerId = 3, ComponentTypeId = 2 },
            new Component { Code = "RAM0000001", Name = "Corsair Vengeance 32GB", Description = "DDR5 6000MHz RAM", ComponentManufacturerId = 2, ComponentTypeId = 3 }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new PC { Id = 3, Name = "Workstation Ultra", Weight = 18.0f, Warranty = 48, CreatedAt = new DateTime(2026, 3, 1, 8, 0, 0), Stock = 3 }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 2 },
            new PCComponent { PCId = 2, ComponentCode = "RAM0000001", Amount = 4 },
            new PCComponent { PCId = 3, ComponentCode = "CPU0000001", Amount = 2 }
        );
    }
}