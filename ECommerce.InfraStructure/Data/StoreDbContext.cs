using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Data;

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();
    public DbSet<ProductType> ProductTypes => Set<ProductType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(120).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1000).IsRequired();
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.Property(p => p.PictureUrl).HasMaxLength(300);
            entity.HasOne(p => p.ProductBrand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.ProductType).WithMany(t => t.Products).HasForeignKey(p => p.TypeId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ProductBrand>().HasIndex(b => b.Name).IsUnique();
        modelBuilder.Entity<ProductType>().HasIndex(t => t.Name).IsUnique();
    }
}
