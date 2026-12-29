# Smart Asset Tracking System (Entity Framework Core — Levels 1–5)

A modern, color-coded **.NET 10 Console Application** built with **C#**, **Entity Framework Core**, and **SQL Server** to manage corporate physical assets across international offices.

This project implements **all five levels (Levels 1–5)** of the *Smart Asset Tracking System* specification, combining Object-Oriented inheritance (TPH), normalized 3NF relational database design, automatic currency conversion, 3-year hardware lifecycle alerts, LINQ search/filtering, multi-format report exports, employee management, maintenance tracking, and an enterprise LINQ dashboard.

---

## Database Architecture & ER Diagram

The database (`SmartAssetTrackingDB`) follows **Third Normal Form (3NF)** to eliminate redundant office data on individual assets:
- **`Offices` (1) → `Employees` (N):** Each corporate office defines its country, currency code, symbol, and exchange rate relative to USD.
- **`Employees` (1) → `Assets` (N):** Assets are assigned to employees, automatically inheriting the employee's office and local currency conversion.
- **Table-Per-Hierarchy (TPH) Inheritance:** `Laptop`, `DesktopComputer`, `MobilePhone`, and `Tablet` inherit from the abstract `Asset` base class and are persisted in `dbo.Assets` with an automatic `Discriminator` column.
- **`Employees` (1) ↔ `AccessBadges` (1):** Strict One-to-One relationship enforced via a unique foreign key (`EmployeeId`), storing each employee's personal security badge number (`BadgeNumber`), access zone, and status.
- **`Assets` (N) ↔ `SoftwareLicenses` (M):** Many-to-Many relationship persisted via the `dbo.AssetSoftwareLicenses` join table, tracking corporate software packages installed across multiple devices.

![Entity Relationship Diagram](diagram.svg?v=3)

---

## Key Features Implemented (Levels 1–5)

### Level 1 & 2 — OOP Inheritance, Full CRUD & Lifecycle Telemetry
- **Asset Hierarchy:** `Asset` (abstract base) → `Laptop`, `DesktopComputer`, `MobilePhone`, `Tablet`.
- **Full CRUD Operations:** Create, Read, Update, and Delete assets persisted directly in SQL Server via `AppDbContext`.
- **LINQ Multi-Level Sorting:** Assets are sorted first by category (`Computers` / `Mobile Devices`) and then chronologically by `PurchaseDate`.
- **3-Year Lifecycle Color Highlighting:**
  - 🟨 **YELLOW:** Less than 3 months (`< 90 days`) remaining in the 3-year lifespan.
  - 🟥 **RED:** Less than 6 months (`< 180 days`) remaining (or expired).
  - ⬜ **NORMAL:** More than 6 months remaining.

### Level 3 — Multi-Office Support & Automatic Currency Conversion
- Pre-configured international offices via EF Core **Data Seeding (`HasData`)** with color-coded console headers:
  - **Stockholm Office** (Sweden — `SEK` / `kr`)
  - **New York Office** (USA — `USD` / `$`)
  - **Berlin Office** (Germany — `EUR` / `€`)
  - **Istanbul Office** (Turkey — `TRY` / `₺`)
- All purchase prices are entered in **USD** and automatically converted to each office's local currency with real-time total valuations per office and per employee.

### Level 4 — Advanced Search, Filtering & File Export
- **LINQ Search:** Search assets by brand, model, employee name, office/country, or purchase year.
- **LINQ Preset Filters:** View only expired assets, computers only, mobile devices only, or assets filtered by a specific office.
- **Report Export:** Generate timestamped reports directly in **`.txt`**, **`.csv`** (Excel-ready), and **`.json`** formats.

### Level 5 — Enterprise Asset Management Features
- **Employee Management & Asset Assignment:** Create, view, and search employees (`FullName`, `Department`, `Email`, `Office`), inspect each employee's assigned hardware and total asset value, and reassign assets between employees.
- **Maintenance Tracking:** Track `LastMaintenanceDate`, `NextMaintenanceDate`, and `MaintenanceNotes` per asset, log maintenance updates, and highlight overdue or upcoming service tasks (`MAINTENANCE DUE SOON`).
- **Dashboard & LINQ Statistics:** Real-time corporate overview displaying total assets, total employees, total company asset value in USD, assigned asset count, assets close to expiration, and the most commonly used asset type.
- **Software License Tracking (Many-to-Many):** Manage corporate software licenses (`Microsoft 365`, `JetBrains`, `Adobe Creative Cloud`), view which devices have each license installed, and assign new licenses to assets.

---

## Project Structure

```text
SmartAssetTrackingEF/
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext, Fluent API relations & Data Seeding
├── Migrations/                  # EF Core database migrations
├── Models/
│   ├── Asset.cs                 # Abstract base entity with currency & maintenance properties
│   ├── DesktopComputer.cs       # Computer subclass
│   ├── Employee.cs              # Employee entity linked to Office
│   ├── Laptop.cs                # Computer subclass
│   ├── MobilePhone.cs           # Mobile Device subclass
│   ├── Office.cs                # Office entity with currency & exchange rate
│   └── Tablet.cs                # Mobile Device subclass
│   ├── AccessBadge.cs           # Security badge entity (1:1 with Employee)
│   ├── SoftwareLicense.cs       # Software license entity (Many-to-Many with Asset)
├── Services/
│   └── AssetService.cs          # Business logic, async EF queries, LINQ stats & exports
├── Program.cs                   # Color-coded interactive 10-option console UI
├── diagram.svg                  # Vector ER Diagram of the database schema (Levels 1–5)
└── README.md                    # Project documentation
```

---

## How to Run & Evaluate (For Instructors)

1. **Clone the repository:**
   ```bash
   git clone [https://github.com](https://github.com/marsilakova/SmartAssetTrackingEF)
   ```
2. **Open the solution** in Visual Studio 2022/2026 (.NET 10).
3. **Update the connection string** in `Data/AppDbContext.cs` if your local SQL Server instance name differs from `USERORG-O08F0UP`.
4. **Apply migrations & seed data** in **Package Manager Console**:
   ```powershell
   Update-Database
   ```
   *This single command creates `SmartAssetTrackingDB` and automatically seeds 4 offices, 5 employees, and 6 sample hardware assets with maintenance schedules.*
5. **Run the application** (`F5`) and explore options `1` through `10` in the console menu.
## Presentation
Project presentation slides (in Swedish) are available in [`docs/FINISHSmartAssetTrackingEF_Presentation.pdf`](docs/FINISHSmartAssetTrackingEF_Presentation.pdf).
