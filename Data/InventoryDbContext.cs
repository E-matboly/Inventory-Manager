using InventoryManager.Models; using Microsoft.EntityFrameworkCore;
namespace InventoryManager.Data;
public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options) {
 public DbSet<Product> Products => Set<Product>(); public DbSet<Supplier> Suppliers => Set<Supplier>(); public DbSet<Category> Categories => Set<Category>(); public DbSet<Brand> Brands => Set<Brand>();
 protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b);
 b.Entity<Product>().HasIndex(x=>x.SKU).IsUnique(); b.Entity<Product>().Property(x=>x.Price).HasPrecision(18,2);
 b.Entity<Category>().HasIndex(x=>x.Name).IsUnique(); b.Entity<Brand>().HasIndex(x=>x.Name).IsUnique();
 b.Entity<Product>().HasOne(x=>x.Category).WithMany(x=>x.Products).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Product>().HasOne(x=>x.Brand).WithMany(x=>x.Products).HasForeignKey(x=>x.BrandId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Product>().HasOne(x=>x.Supplier).WithMany(x=>x.Products).HasForeignKey(x=>x.SupplierId).OnDelete(DeleteBehavior.Restrict);
 }
}