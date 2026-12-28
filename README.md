# Smart Asset Tracking System (Entity Framework Core — Level 4)

A modern, color-coded **.NET 10 Console Application** built with **C#**, **Entity Framework Core**, and **SQL Server** to manage corporate physical assets across international offices.

This project implements **Levels 1 through 4** of the *Smart Asset Tracking System* specification, featuring Object-Oriented inheritance (TPH), normalized 3NF relational database design, automatic currency conversion, 3-year hardware lifecycle alerts, LINQ search/filtering, and multi-format report exports.

---

## Database Architecture & ER Diagram

The database (`SmartAssetTrackingDB`) follows **Third Normal Form (3NF)** to eliminate redundant office data on individual assets:
- **`Offices` (1) → `Employees` (N):** Each corporate office defines its country, currency code, symbol, and exchange rate relative to USD.
- **`Employees` (1) → `Assets` (N):** Assets are assigned to employees, automatically inheriting the employee's office and local currency conversion.
- **Table-Per-Hierarchy (TPH) Inheritance:** `Laptop`, `DesktopComputer`, `MobilePhone`, and `Tablet` inherit from the abstract `Asset` base class and are persisted in `dbo.Assets` with an automatic `Discriminator` column.

![Entity Relationship Diagram](diagram.svg)

---

## Key Features Implemented (Levels 1–4)

### Level 1 & 2 — OOP Inheritance, Full CRUD & Lifecycle Telemetry
- **Asset Hierarchy:** `Asset` (abstract base) → `Laptop`, `DesktopComputer`, `MobilePhone`, `Tablet`.
- **Full CRUD Operations:** Create, Read, Update, and Delete assets persisted directly in SQL Server via `AppDbContext`.
- **LINQ Multi-Level Sorting:** Assets are sorted first by category (`Computers` / `Mobile Devices`) and then chronologically by `PurchaseDate`.
- **3-Year Lifecycle Color Highlighting:**
  - 🟨 **YELLOW:** Less than 3 months (`< 90 days`) remaining in the 3-year lifespan.
  - 🟥 **RED:** Less than 6 months (`< 180 days`) remaining (or expired).
  - ⬜ **NORMAL:** More than 6 months remaining.

### Level 3 — Multi-Office Support & Automatic Currency Conversion
- Pre-configured international offices via EF Core **Data Seeding (`HasData`)**:
  - **Stockholm Office** (Sweden — `SEK` / `kr`)
  - **New York Office** (USA — `USD` / `$`)
  - **Berlin Office** (Germany — `EUR` / `€`)
  - **Istanbul Office** (Turkey — `TRY` / `₺`)
- All purchase prices are entered in **USD** and automatically converted to each office's local currency with real-time total valuations per office and per employee.

### Level 4 — Advanced Search, Filtering & File Export
- **LINQ Search:** Search assets by brand, model, employee name, office/country, or purchase year.
- **LINQ Preset Filters:** View only expired assets, computers only, mobile devices only, or assets filtered by a specific office.
- **Report Export:** Generate timestamped reports directly in **`.txt`**, **`.csv`** (Excel-ready), and **`.json`** formats.

---

## Project Structure

```text
SmartAssetTrackingEF/
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext, Fluent API relations & Data Seeding
├── Migrations/                  # EF Core database migrations
├── Models/
│   ├── Asset.cs                 # Abstract base entity with currency conversion logic
│   ├── DesktopComputer.cs       # Computer subclass
│   ├── Employee.cs              # Employee entity linked to Office
│   ├── Laptop.cs                # Computer subclass
│   ├── MobilePhone.cs           # Mobile Device subclass
│   ├── Office.cs                # Office entity with currency & exchange rate
│   └── Tablet.cs                # Mobile Device subclass
├── Services/
│   └── AssetService.cs          # Business logic, async EF queries, LINQ filters & exports
├── Program.cs                   # Color-coded interactive console UI & input validation
├── diagram.svg                  # Vector ER Diagram of the database schema
└── README.md                    # Project documentation
```

---

## How to Run & Evaluate (For Instructors)

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   ```
2. **Open the solution** in Visual Studio 2022/2026 (.NET 10).
3. **Update the connection string** in `Data/AppDbContext.cs` if your local SQL Server instance name differs from `USERORG-O08F0UP`.
4. **Apply migrations & seed data** in **Package Manager Console**:
   ```powershell
   Update-Database
   ```
   *This single command creates `SmartAssetTrackingDB` and automatically seeds 4 offices, 5 employees, and 6 sample hardware assets.*
5. **Run the application** (`F5`) and explore options `1` through `10` in the console menu.
