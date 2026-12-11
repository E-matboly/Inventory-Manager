using InventoryManager.Models; using Microsoft.EntityFrameworkCore;
namespace InventoryManager.Data;
public static class DbSeeder { public static async Task SeedAsync(InventoryDbContext db) {
 if (!await db.Categories.AnyAsync()) { db.Categories.AddRange(new[]{"Electronics","Home","Office","Sports","Toys","Accessories"}.Select(n=>new Category{Name=n,Description=$"{n} category"})); await db.SaveChangesAsync(); }
 if (!await db.Brands.AnyAsync()) { db.Brands.AddRange(new[]{"Northstar","Acme","Evergreen","Nova","UrbanCo","Brightline"}.Select(n=>new Brand{Name=n,Description=$"{n} brand"})); await db.SaveChangesAsync(); }
 if (!await db.Suppliers.AnyAsync()) { for(int i=1;i<=6;i++) db.Suppliers.Add(new Supplier{Name=$"Supplier {i}",Email=$"supplier{i}@example.com",Phone=$"+1-555-010{i}"}); await db.SaveChangesAsync(); }
 if (!await db.Products.AnyAsync()) { var cats=await db.Categories.OrderBy(x=>x.Id).ToListAsync(); var brands=await db.Brands.OrderBy(x=>x.Id).ToListAsync(); var sups=await db.Suppliers.OrderBy(x=>x.Id).ToListAsync(); for(int i=1;i<=12;i++) db.Products.Add(new Product{Name=$"Demo Product {i}",SKU=$"DEMO-{i:000}",Price=10m+i*2.5m,StockQuantity=i==1?0:i==2?3:8+i,CategoryId=cats[(i-1)%(cats.Count-1)].Id,BrandId=brands[(i-1)%(brands.Count-1)].Id,SupplierId=sups[(i-1)%(sups.Count-1)].Id}); await db.SaveChangesAsync(); }
 }} }