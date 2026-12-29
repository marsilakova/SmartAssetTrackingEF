using Microsoft.EntityFrameworkCore;
using SmartAssetTrackingEF.Models;

namespace SmartAssetTrackingEF.Data;

public class AppDbContext : DbContext
{
    public DbSet<Office> Offices => Set<Office>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AccessBadge> AccessBadges => Set<AccessBadge>();
    public DbSet<SoftwareLicense> SoftwareLicenses => Set<SoftwareLicense>();

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Laptop> Laptops => Set<Laptop>();
    public DbSet<DesktopComputer> DesktopComputers => Set<DesktopComputer>();
    public DbSet<MobilePhone> MobilePhones => Set<MobilePhone>();
    public DbSet<Tablet> Tablets => Set<Tablet>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=USERORG-O08F0UP;Database=SmartAssetTrackingDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Office>()
            .Property(o => o.ExchangeRateToUsd)
            .HasPrecision(18, 4);

        modelBuilder.Entity<Asset>()
            .Property(a => a.PriceUSD)
            .HasPrecision(18, 2);

        // Configure 1:N relationship: Office -> Employees
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Office)
            .WithMany(o => o.Employees)
            .HasForeignKey(e => e.OfficeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure 1:N relationship: Employee -> Assets
        modelBuilder.Entity<Asset>()
            .HasOne(a => a.Employee)
            .WithMany(e => e.AssignedAssets)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
        // Configure strict 1:1 relationship: Employee <-> AccessBadge
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.AccessBadge)
            .WithOne(b => b.Employee)
            .HasForeignKey<AccessBadge>(b => b.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed AccessBadges (1:1 with seeded Employees)
        modelBuilder.Entity<AccessBadge>().HasData(
            new AccessBadge { Id = 1, BadgeNumber = "SEC-1001", AccessZone = "Server Room & R&D", IssuedDate = new DateTime(2024, 1, 15), IsActive = true, EmployeeId = 1 },
            new AccessBadge { Id = 2, BadgeNumber = "SEC-1002", AccessZone = "Design Studio", IssuedDate = new DateTime(2024, 3, 10), IsActive = true, EmployeeId = 2 },
            new AccessBadge { Id = 3, BadgeNumber = "SEC-2001", AccessZone = "Executive & Finance", IssuedDate = new DateTime(2023, 11, 1), IsActive = true, EmployeeId = 3 },
            new AccessBadge { Id = 4, BadgeNumber = "SEC-3001", AccessZone = "All Floors (IT Admin)", IssuedDate = new DateTime(2024, 2, 20), IsActive = true, EmployeeId = 4 },
            new AccessBadge { Id = 5, BadgeNumber = "SEC-4001", AccessZone = "Sales Floor", IssuedDate = new DateTime(2024, 4, 5), IsActive = true, EmployeeId = 5 }
        );

        // 1. Seed Offices
        modelBuilder.Entity<Office>().HasData(
            new Office { Id = 1, Name = "Stockholm Office", Country = "Sweden", Currency = "SEK", CurrencySymbol = "kr", ExchangeRateToUsd = 10.50m },
            new Office { Id = 2, Name = "New York Office", Country = "USA", Currency = "USD", CurrencySymbol = "$", ExchangeRateToUsd = 1.00m },
            new Office { Id = 3, Name = "Berlin Office", Country = "Germany", Currency = "EUR", CurrencySymbol = "€", ExchangeRateToUsd = 0.92m },
            new Office { Id = 4, Name = "Istanbul Office", Country = "Turkey", Currency = "TRY", CurrencySymbol = "₺", ExchangeRateToUsd = 35.00m }
        );

        // 2. Seed Employees
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FullName = "Anna Lindqvist", Department = "Engineering", Email = "anna.l@company.com", OfficeId = 1 },
            new Employee { Id = 2, FullName = "Sofia Berg", Department = "Design", Email = "sofia.b@company.com", OfficeId = 1 },
            new Employee { Id = 3, FullName = "Michael Brown", Department = "Finance", Email = "michael.b@company.com", OfficeId = 2 },
            new Employee { Id = 4, FullName = "Erik Svensson", Department = "IT Support", Email = "erik.s@company.com", OfficeId = 3 },
            new Employee { Id = 5, FullName = "Mehmet Yilmaz", Department = "Sales", Email = "mehmet.y@company.com", OfficeId = 4 }
        );
        // 3. Seed Assets assigned to Employees (including Level 5 Maintenance Tracking)
        modelBuilder.Entity<Laptop>().HasData(
            new Laptop
            {
                Id = 1,
                Brand = "Apple",
                Model = "MacBook Pro 16",
                PurchaseDate = new DateTime(2024, 2, 10),
                PriceUSD = 2200m,
                SerialNumber = "SN-MBP-1001",
                WarrantyExpirationDate = new DateTime(2027, 2, 10),
                LastMaintenanceDate = new DateTime(2026, 7, 10),
                NextMaintenanceDate = new DateTime(2027, 1, 10), // Due soon!
                MaintenanceNotes = "Battery health check & thermal paste cleaning",
                EmployeeId = 1
            },
            new Laptop
            {
                Id = 2,
                Brand = "Lenovo",
                Model = "ThinkPad X1 Carbon",
                PurchaseDate = new DateTime(2024, 5, 15),
                PriceUSD = 1850m,
                SerialNumber = "SN-TPX-1002",
                WarrantyExpirationDate = new DateTime(2027, 5, 15),
                LastMaintenanceDate = new DateTime(2026, 8, 1),
                NextMaintenanceDate = new DateTime(2027, 2, 1),
                MaintenanceNotes = "Keyboard replacement completed",
                EmployeeId = 4
            }
        );

        modelBuilder.Entity<DesktopComputer>().HasData(
            new DesktopComputer
            {
                Id = 3,
                Brand = "Dell",
                Model = "OptiPlex 7010",
                PurchaseDate = new DateTime(2025, 6, 1),
                PriceUSD = 1300m,
                SerialNumber = "SN-DEL-2001",
                WarrantyExpirationDate = new DateTime(2028, 6, 1),
                LastMaintenanceDate = new DateTime(2026, 11, 15),
                NextMaintenanceDate = new DateTime(2027, 5, 15),
                MaintenanceNotes = "RAM upgrade to 32GB & dust cleaning",
                EmployeeId = 3
            }
        );

        modelBuilder.Entity<MobilePhone>().HasData(
            new MobilePhone
            {
                Id = 4,
                Brand = "Samsung",
                Model = "Galaxy S24",
                PurchaseDate = new DateTime(2024, 1, 20),
                PriceUSD = 950m,
                SerialNumber = "SN-SAM-3001",
                WarrantyExpirationDate = new DateTime(2026, 1, 20),
                LastMaintenanceDate = new DateTime(2026, 6, 20),
                NextMaintenanceDate = new DateTime(2026, 12, 20), // Overdue / Due soon!
                MaintenanceNotes = "Screen protector & charging port inspection",
                EmployeeId = 5
            },
            new MobilePhone
            {
                Id = 5,
                Brand = "Apple",
                Model = "iPhone 15 Pro",
                PurchaseDate = new DateTime(2025, 9, 10),
                PriceUSD = 1199m,
                SerialNumber = "SN-IPH-3002",
                WarrantyExpirationDate = new DateTime(2027, 9, 10),
                LastMaintenanceDate = new DateTime(2026, 9, 10),
                NextMaintenanceDate = new DateTime(2027, 9, 10),
                MaintenanceNotes = "Annual OS diagnostics",
                EmployeeId = 2
            }
        );

        modelBuilder.Entity<Tablet>().HasData(
            new Tablet
            {
                Id = 6,
                Brand = "Apple",
                Model = "iPad Air M2",
                PurchaseDate = new DateTime(2025, 11, 5),
                PriceUSD = 799m,
                SerialNumber = "SN-IPD-4001",
                WarrantyExpirationDate = new DateTime(2027, 11, 5),
                LastMaintenanceDate = new DateTime(2026, 11, 5),
                NextMaintenanceDate = new DateTime(2027, 11, 5),
                MaintenanceNotes = "Initial setup & MDM profile check",
                EmployeeId = 1
            }
        );


        //// 3. Seed Assets assigned to Employees
        //modelBuilder.Entity<Laptop>().HasData(
        //    new Laptop { Id = 1, Brand = "Apple", Model = "MacBook Pro 16", PurchaseDate = new DateTime(2024, 2, 10), PriceUSD = 2200m, SerialNumber = "SN-MBP-1001", WarrantyExpirationDate = new DateTime(2027, 2, 10), EmployeeId = 1 },
        //    new Laptop { Id = 2, Brand = "Lenovo", Model = "ThinkPad X1 Carbon", PurchaseDate = new DateTime(2024, 5, 15), PriceUSD = 1850m, SerialNumber = "SN-TPX-1002", WarrantyExpirationDate = new DateTime(2027, 5, 15), EmployeeId = 4 }
        //);

        //modelBuilder.Entity<DesktopComputer>().HasData(
        //    new DesktopComputer { Id = 3, Brand = "Dell", Model = "OptiPlex 7010", PurchaseDate = new DateTime(2025, 6, 1), PriceUSD = 1300m, SerialNumber = "SN-DEL-2001", WarrantyExpirationDate = new DateTime(2028, 6, 1), EmployeeId = 3 }
        //);

        //modelBuilder.Entity<MobilePhone>().HasData(
        //    new MobilePhone { Id = 4, Brand = "Samsung", Model = "Galaxy S24", PurchaseDate = new DateTime(2024, 1, 20), PriceUSD = 950m, SerialNumber = "SN-SAM-3001", WarrantyExpirationDate = new DateTime(2026, 1, 20), EmployeeId = 5 },
        //    new MobilePhone { Id = 5, Brand = "Apple", Model = "iPhone 15 Pro", PurchaseDate = new DateTime(2025, 9, 10), PriceUSD = 1199m, SerialNumber = "SN-IPH-3002", WarrantyExpirationDate = new DateTime(2027, 9, 10), EmployeeId = 2 }
        //);

        //modelBuilder.Entity<Tablet>().HasData(
        //    new Tablet { Id = 6, Brand = "Apple", Model = "iPad Air M2", PurchaseDate = new DateTime(2025, 11, 5), PriceUSD = 799m, SerialNumber = "SN-IPD-4001", WarrantyExpirationDate = new DateTime(2027, 11, 5), EmployeeId = 1 }
        //);
        // Configure Many-to-Many (N:M) relationship: Asset <-> SoftwareLicense
        modelBuilder.Entity<Asset>()
            .HasMany(a => a.SoftwareLicenses)
            .WithMany(s => s.Assets)
            .UsingEntity<Dictionary<string, object>>(
                "AssetSoftwareLicenses",
                j => j.HasOne<SoftwareLicense>().WithMany().HasForeignKey("SoftwareLicenseId"),
                j => j.HasOne<Asset>().WithMany().HasForeignKey("AssetId"),
                j =>
                {
                    j.HasKey("AssetId", "SoftwareLicenseId");
                    j.HasData(
                        new { AssetId = 1, SoftwareLicenseId = 1 }, // MacBook Pro -> Microsoft 365
                        new { AssetId = 1, SoftwareLicenseId = 2 }, // MacBook Pro -> JetBrains Rider
                        new { AssetId = 1, SoftwareLicenseId = 3 }, // MacBook Pro -> Adobe Creative Cloud
                        new { AssetId = 2, SoftwareLicenseId = 1 }, // ThinkPad X1 -> Microsoft 365
                        new { AssetId = 2, SoftwareLicenseId = 2 }, // ThinkPad X1 -> JetBrains Rider
                        new { AssetId = 3, SoftwareLicenseId = 1 }, // Dell OptiPlex -> Microsoft 365
                        new { AssetId = 4, SoftwareLicenseId = 1 }, // Galaxy S24 -> Microsoft 365
                        new { AssetId = 5, SoftwareLicenseId = 1 }, // iPhone 15 Pro -> Microsoft 365
                        new { AssetId = 6, SoftwareLicenseId = 3 }  // iPad Air -> Adobe Creative Cloud
                    );
                });

        // Seed Software Licenses (N:M)
        modelBuilder.Entity<SoftwareLicense>().HasData(
            new SoftwareLicense { Id = 1, Name = "Microsoft 365 Business", Vendor = "Microsoft", AnnualCostUsd = 150m },
            new SoftwareLicense { Id = 2, Name = "JetBrains All Products", Vendor = "JetBrains", AnnualCostUsd = 289m },
            new SoftwareLicense { Id = 3, Name = "Adobe Creative Cloud", Vendor = "Adobe", AnnualCostUsd = 599m }
        );

    }


}
