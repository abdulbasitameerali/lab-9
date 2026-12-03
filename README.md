# Lab 09 — BasitStock Inventory Management System (ASP.NET Core MVC)

**Student:** Abdul Basit  
**Roll Number:** 24-ST-022  
**Tech Stack:** ASP.NET Core 8.0 MVC, C#, ADO.NET (`Microsoft.Data.SqlClient`), SQL Server LocalDB, Bootstrap 5  

---

## Overview

**BasitStock** is an ASP.NET Core MVC web application built for **Lab 09** that performs full **CRUD (Create, Read, Update, Delete)** operations against Microsoft SQL Server using parameterized ADO.NET queries via `Microsoft.Data.SqlClient`.

### Key Features
- **Overview Dashboard (`/`)**: Live inventory KPIs (total products, total units in stock, total catalog value, low/out-of-stock count) and recently added items.
- **Inventory Catalog (`/Products`)**: Search by title, SKU, or description, and filter by category or stock status with status-aware badges.
- **Item Details (`/Products/Details/{id}`)**: Dedicated detail view displaying SKU, category, stock quantity, pricing, description, and creation timestamp.
- **Create & Edit (`/Products/Create`, `/Products/Edit/{id}`)**: Validated forms with anti-forgery protection, quick sample image presets, and a real-time live product card preview.
- **Delete Confirmation (`/Products/Delete/{id}`)**: Safe confirmation screen displaying item details before permanent deletion.

---

## Project Structure

```text
├── BasitInventoryMvc.sln
├── sql/
│   └── CreateInventoryDb.sql
└── BasitInventoryMvc/
    ├── Controllers/
    │   ├── HomeController.cs
    │   └── ProductsController.cs
    ├── Data/
    │   ├── ISqlConnectionFactory.cs
    │   ├── SqlConnectionFactory.cs
    │   ├── IInventoryRepository.cs
    │   └── SqlInventoryRepository.cs
    ├── Models/
    │   ├── DashboardViewModel.cs
    │   ├── ErrorViewModel.cs
    │   ├── InventoryItem.cs
    │   ├── InventorySummary.cs
    │   └── ProductListViewModel.cs
    ├── Properties/
    │   └── launchSettings.json
    ├── Views/
    │   ├── Home/
    │   ├── Products/
    │   └── Shared/
    ├── wwwroot/
    │   ├── css/site.css
    │   ├── js/site.js
    │   └── images/products/
    ├── Program.cs
    ├── appsettings.json
    └── BasitInventoryMvc.csproj
```

---

## Database Setup (SQL Server / LocalDB)

1. Run `sql/CreateInventoryDb.sql` in **SQL Server Management Studio (SSMS)**, **Visual Studio SQL Server Object Explorer**, or using `sqlcmd`:

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i sql\CreateInventoryDb.sql
   ```

2. Verify the connection string in `BasitInventoryMvc/appsettings.json`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BasitInventoryDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
   }
   ```

---

## Running the Application

Open `BasitInventoryMvc.sln` in **Visual Studio 2022** and press **F5**, or run from the CLI:

```powershell
cd BasitInventoryMvc
dotnet restore
dotnet run
```

Then open the local URL printed in the terminal (e.g., `http://localhost:5222`).
