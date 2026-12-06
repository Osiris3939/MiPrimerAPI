using Microsoft.EntityFrameworkCore;
using MiPrimerAPI.Models;

namespace MiPrimerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Price).HasColumnType("decimal(18,2)");

            entity.HasData(
                new Product { Id = 1, Name = "Laptop Dell Latitude 5440", Price = 48500.00m },
                new Product { Id = 2, Name = "Monitor LG 27\" 4K IPS", Price = 21900.00m },
                new Product { Id = 3, Name = "Teclado Mecánico Keychron K2", Price = 5400.00m },
                new Product { Id = 4, Name = "Mouse Logitech MX Master 3S", Price = 6200.00m }
            );
        });
    }
}
