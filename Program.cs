using InventoryManager.Data; using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<InventoryDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.UseAuthorization();
app.MapControllerRoute(name:"default", pattern:"{controller=Dashboard}/{action=Index}/{id?}");
using (var scope=app.Services.CreateScope()) { var db=scope.ServiceProvider.GetRequiredService<InventoryDbContext>(); if (app.Configuration.GetValue<bool>("Database:ApplyMigrations")) { db.Database.Migrate(); await DbSeeder.SeedAsync(db); } }
app.Run();