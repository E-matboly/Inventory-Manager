# Inventory Manager

ASP.NET Core MVC inventory management assignment built for **.NET 8**, EF Core 8, and SQL Server.

## Features
- Dashboard totals and up to five low-stock products.
- Full MVC CRUD for Products and Suppliers.
- AJAX modal CRUD for Categories and Brands.
- SQL-side search, filtering, and 5-row pagination.
- Unique SKU/category/brand indexes, restricted lookup deletes, validation, and demo seeding.

## Prerequisites
- .NET 8 SDK
- SQL Server Express / Developer / LocalDB
- EF Core CLI: `dotnet tool install --global dotnet-ef --version 8.0.11`

## Configure SQL Server
Edit `ConnectionStrings:DefaultConnection` in `appsettings.json` for your SQL Server instance. Keep passwords and production secrets out of source control; use user-secrets or environment variables.

## Create database and apply migrations
The initial migration is included. From this directory:

```powershell
dotnet restore
dotnet ef database update
```

To automatically apply migrations and seed on application startup, set `Database:ApplyMigrations` to `true`. Otherwise seed explicitly by temporarily enabling it, or call `DbSeeder.SeedAsync` from a local startup configuration.

## Run

```powershell
dotnet run
```
Open the HTTPS URL printed by the CLI.

## Demo data
The seeder creates at least 12 products, 6 suppliers, 6 categories, and 6 brands, including zero-stock and low-stock products. It is idempotent and can be run again safely.

## GitHub submission
Commit the source, migrations, README, and screenshots. Do not commit credentials, `bin`, or `obj`. If the repository is private, grant the instructor access.

## Screenshots to capture
1. Dashboard showing totals and low-stock products.
2. Products search with filters and pagination.
3. AJAX Category/Brand form showing a server-side validation error.
