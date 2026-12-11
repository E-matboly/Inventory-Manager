using InventoryManager.Data; using InventoryManager.Models; using Microsoft.EntityFrameworkCore; using Microsoft.EntityFrameworkCore.Infrastructure; using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace InventoryManager.Migrations;
[DbContext(typeof(InventoryDbContext))]
[Migration("202612110001_InitialCreate")]
public partial class InitialCreate : Migration {
 protected override void Up(MigrationBuilder m) {
 m.CreateTable("Brands", t=>new { Id=t.Column<int>(type:"int",nullable:false).Annotation("SqlServer:Identity","1, 1"), Name=t.Column<string>(type:"nvarchar(80)",maxLength:80,nullable:false), Description=t.Column<string>(type:"nvarchar(250)",maxLength:250,nullable:true)}, c=>c.PrimaryKey("PK_Brands",x=>x.Id));
 m.CreateTable("Categories", t=>new { Id=t.Column<int>(type:"int",nullable:false).Annotation("SqlServer:Identity","1, 1"), Name=t.Column<string>(type:"nvarchar(80)",maxLength:80,nullable:false), Description=t.Column<string>(type:"nvarchar(250)",maxLength:250,nullable:true)}, c=>c.PrimaryKey("PK_Categories",x=>x.Id));
 m.CreateTable("Suppliers", t=>new { Id=t.Column<int>(type:"int",nullable:false).Annotation("SqlServer:Identity","1, 1"), Name=t.Column<string>(type:"nvarchar(120)",maxLength:120,nullable:false), Email=t.Column<string>(type:"nvarchar(254)",maxLength:254,nullable:false), Phone=t.Column<string>(type:"nvarchar(30)",maxLength:30,nullable:true)}, c=>c.PrimaryKey("PK_Suppliers",x=>x.Id));
 m.CreateTable("Products", t=>new { Id=t.Column<int>(type:"int",nullable:false).Annotation("SqlServer:Identity","1, 1"), Name=t.Column<string>(type:"nvarchar(120)",maxLength:120,nullable:false), SKU=t.Column<string>(type:"nvarchar(40)",maxLength:40,nullable:false), Price=t.Column<decimal>(type:"decimal(18,2)",precision:18,scale:2,nullable:false), StockQuantity=t.Column<int>(type:"int",nullable:false), CategoryId=t.Column<int>(type:"int",nullable:false), BrandId=t.Column<int>(type:"int",nullable:false), SupplierId=t.Column<int>(type:"int",nullable:false)}, c=>{c.PrimaryKey("PK_Products",x=>x.Id);c.ForeignKey("FK_Products_Brands_BrandId","Brands","Id",onDelete:ReferentialAction.Restrict);c.ForeignKey("FK_Products_Categories_CategoryId","Categories","Id",onDelete:ReferentialAction.Restrict);c.ForeignKey("FK_Products_Suppliers_SupplierId","Suppliers","Id",onDelete:ReferentialAction.Restrict);});
 m.CreateIndex("IX_Brands_Name","Brands","Name",unique:true);m.CreateIndex("IX_Categories_Name","Categories","Name",unique:true);m.CreateIndex("IX_Products_SKU","Products","SKU",unique:true);m.CreateIndex("IX_Products_BrandId","Products","BrandId");m.CreateIndex("IX_Products_CategoryId","Products","CategoryId");m.CreateIndex("IX_Products_SupplierId","Products","SupplierId");
 }
 protected override void Down(MigrationBuilder m) {m.DropTable("Products");m.DropTable("Brands");m.DropTable("Categories");m.DropTable("Suppliers");}
}
