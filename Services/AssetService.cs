using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SmartAssetTrackingEF.Data;
using SmartAssetTrackingEF.Models;

namespace SmartAssetTrackingEF.Services;

// DTO for Level 5 Dashboard & Statistics
public class DashboardStats
{
    public int TotalAssets { get; set; }
    public int TotalEmployees { get; set; }
    public decimal TotalCompanyValueUsd { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int AssignedAssetsCount { get; set; }
    public string MostCommonAssetType { get; set; } = "N/A";
    public int MostCommonAssetTypeCount { get; set; }
}

public class AssetService
{
    private readonly AppDbContext _context;

    public AssetService(AppDbContext context)
    {
        _context = context;
    }

    // Read all offices with their employees and assets (Level 3)
    public async Task<List<Office>> GetAllOfficesAsync()
    {
        return await _context.Offices
            .Include(o => o.Employees)
                .ThenInclude(e => e.AssignedAssets)
            .OrderBy(o => o.Id)
            .ToListAsync();
    }

    // Create a new office (Level 3)
    public async Task AddOfficeAsync(Office office)
    {
        _context.Offices.Add(office);
        await _context.SaveChangesAsync();
    }

    // Read all employees with their office and assigned assets (Level 5)
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _context.Employees
            .Include(e => e.Office)
            .Include(e => e.AccessBadge)
            .Include(e => e.AssignedAssets)
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    // Search employees by name, department, email, or office (Level 5)
    public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
    {
        var employees = await GetAllEmployeesAsync();
        string term = searchTerm.Trim();

        return employees.Where(e =>
            e.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            e.Department.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            e.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            (e.Office != null && e.Office.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    //// Create a new employee (Level 5)
    //public async Task AddEmployeeAsync(Employee employee)
    //{
    //    _context.Employees.Add(employee);
    //    await _context.SaveChangesAsync();
    //}
    // Create a new employee and automatically issue a 1:1 AccessBadge
    public async Task AddEmployeeAsync(Employee employee)
    {
        employee.AccessBadge ??= new AccessBadge
        {
            BadgeNumber = $"SEC-{Random.Shared.Next(5000, 9999)}",
            AccessZone = $"{employee.Department} Zone",
            IssuedDate = DateTime.Today,
            IsActive = true
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }

    // Read all assets sorted by category first, then by purchase date (Level 2)
    public async Task<List<Asset>> GetAllAssetsSortedAsync()
    {
        var assets = await _context.Assets
            .Include(a => a.Employee)
                .ThenInclude(e => e!.Office)
                            .Include(a => a.SoftwareLicenses)
            .ToListAsync();

        return assets
            .OrderBy(a => a.AssetCategory)
            .ThenBy(a => a.PurchaseDate)
            .ToList();
    }

    // Create a new asset (Level 1 & 2)
    public async Task AddAssetAsync(Asset asset)
    {
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
    }

    // Find asset by Id
    public async Task<Asset?> GetAssetByIdAsync(int id)
    {
        return await _context.Assets
            .Include(a => a.Employee)
                .ThenInclude(e => e!.Office)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // Update an existing asset (Level 2 & 5 reassignment)
    public async Task UpdateAssetAsync(Asset asset)
    {
        _context.Assets.Update(asset);
        await _context.SaveChangesAsync();
    }

    // Delete an asset by Id (Level 2)
    public async Task<bool> DeleteAssetAsync(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset is null)
        {
            return false;
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return true;
    }

    // Level 5: Update maintenance schedule and notes for an asset
    public async Task<bool> UpdateMaintenanceAsync(int assetId, DateTime lastDate, DateTime nextDate, string notes)
    {
        var asset = await _context.Assets.FindAsync(assetId);
        if (asset is null)
        {
            return false;
        }

        asset.LastMaintenanceDate = lastDate;
        asset.NextMaintenanceDate = nextDate;
        asset.MaintenanceNotes = notes;

        await _context.SaveChangesAsync();
        return true;
    }

    // Level 5: Get assets whose next maintenance date is overdue or within the next 30 days
    public async Task<List<Asset>> GetMaintenanceDueSoonAsync()
    {
        var assets = await GetAllAssetsSortedAsync();
        DateTime threshold = DateTime.Today.AddDays(30);

        return assets
            .Where(a => a.NextMaintenanceDate.HasValue && a.NextMaintenanceDate.Value.Date <= threshold)
            .OrderBy(a => a.NextMaintenanceDate)
            .ToList();
    }

    // Level 5: Calculate all Dashboard & Statistics metrics using LINQ
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var assets = await GetAllAssetsSortedAsync();
        var employees = await GetAllEmployeesAsync();
        DateTime today = DateTime.Today;

        var topTypeGroup = assets
            .GroupBy(a => a.AssetType)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        return new DashboardStats
        {
            TotalAssets = assets.Count,
            TotalEmployees = employees.Count,
            TotalCompanyValueUsd = assets.Sum(a => a.PriceUSD),
            ExpiringSoonCount = assets.Count(a => (a.PurchaseDate.AddYears(3) - today).TotalDays < 180),
            AssignedAssetsCount = assets.Count(a => a.EmployeeId > 0),
            MostCommonAssetType = topTypeGroup?.Key ?? "N/A",
            MostCommonAssetTypeCount = topTypeGroup?.Count() ?? 0
        };
    }

    // Search assets by brand, model, office, employee, or purchase year (Level 4)
    public async Task<List<Asset>> SearchAssetsAsync(string searchTerm)
    {
        var assets = await GetAllAssetsSortedAsync();
        string term = searchTerm.Trim();

        return assets.Where(a =>
            a.Brand.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            a.Model.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            (a.Employee != null && a.Employee.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
            (a.Office != null && (a.Office.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                  a.Office.Country.Contains(term, StringComparison.OrdinalIgnoreCase))) ||
            a.PurchaseDate.Year.ToString().Equals(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Filter assets by preset criteria (Level 4)
    public async Task<List<Asset>> FilterAssetsAsync(string filterType, int? officeId = null)
    {
        var assets = await GetAllAssetsSortedAsync();
        DateTime today = DateTime.Today;

        return filterType switch
        {
            "expired" => assets.Where(a => a.PurchaseDate.AddYears(3) < today).ToList(),
            "computers" => assets.Where(a => a.AssetCategory == "Computers").ToList(),
            "mobile" => assets.Where(a => a.AssetCategory == "Mobile Devices").ToList(),
            "office" when officeId.HasValue => assets.Where(a => a.Office?.Id == officeId.Value).ToList(),
            _ => assets
        };
    }

    // Calculate lifecycle status and console color (3-year lifetime rule)
    public static string GetLifecycleStatus(DateTime purchaseDate, out ConsoleColor? color)
    {
        double daysLeft = (purchaseDate.AddYears(3) - DateTime.Today).TotalDays;

        if (daysLeft < 0)
        {
            color = ConsoleColor.Red;
            return "EXPIRED";
        }

        if (daysLeft < 90)
        {
            color = ConsoleColor.Yellow;
            return "YELLOW (<3m)";
        }

        if (daysLeft < 180)
        {
            color = ConsoleColor.Red;
            return "RED (<6m)";
        }

        color = null;
        return "NORMAL";
    }

    // Export reports to TXT, CSV, and JSON files (Level 4 & 5)
    public async Task<string> ExportReportAsync(string format)
    {
        var assets = await GetAllAssetsSortedAsync();
        string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        string fileName = $"asset_report_{DateTime.Now:yyyyMMdd_HHmmss}.{format.ToLower()}";
        string fullPath = Path.Combine(projectRoot, fileName);

        switch (format.ToLower())
        {
            case "csv":
                var csv = new StringBuilder();
                csv.AppendLine("Id,Category,Type,Brand,Model,SerialNumber,Employee,Office,Country,PurchaseDate,WarrantyExpiration,LastMaintenance,NextMaintenance,MaintenanceNotes,PriceUSD,LocalPrice,Currency,Status");
                foreach (var a in assets)
                {
                    string status = GetLifecycleStatus(a.PurchaseDate, out _);
                    csv.AppendLine(string.Join(",",
                        a.Id,
                        a.AssetCategory,
                        a.AssetType,
                        $"\"{a.Brand}\"",
                        $"\"{a.Model}\"",
                        a.SerialNumber,
                        $"\"{a.Employee?.FullName ?? "-"}\"",
                        $"\"{a.Office?.Name ?? "-"}\"",
                        a.Office?.Country ?? "-",
                        a.PurchaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        a.WarrantyExpirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        a.LastMaintenanceDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "-",
                        a.NextMaintenanceDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "-",
                        $"\"{a.MaintenanceNotes ?? "-"}\"",
a.PriceUSD.ToString(CultureInfo.InvariantCulture),
a.LocalPrice.ToString(CultureInfo.InvariantCulture),
a.CurrencyCode,
status));
                }
                await File.WriteAllTextAsync(fullPath, csv.ToString(), Encoding.UTF8);
                break;
            case "json":
                var exportData = assets.Select(a => new
                {
                    a.Id,
                    a.AssetCategory,
                    a.AssetType,
                    a.Brand,
                    a.Model,
                    a.SerialNumber,
                    Employee = a.Employee?.FullName ?? "-",
                    Office = a.Office?.Name ?? "-",
                    Country = a.Office?.Country ?? "-",
                    PurchaseDate = a.PurchaseDate.ToString("yyyy-MM-dd"),
                    WarrantyExpirationDate = a.WarrantyExpirationDate.ToString("yyyy-MM-dd"),
                    LastMaintenanceDate = a.LastMaintenanceDate?.ToString("yyyy-MM-dd"),
                    NextMaintenanceDate = a.NextMaintenanceDate?.ToString("yyyy-MM-dd"),
                    a.MaintenanceNotes,
                    a.PriceUSD,
                    a.LocalPrice,
                    a.CurrencyCode,
                    Status = GetLifecycleStatus(a.PurchaseDate, out _)
                });
                string json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(fullPath, json, Encoding.UTF8);
                break;
            default: // txt
                var txt = new StringBuilder();
                txt.AppendLine("=== SMART ASSET TRACKING REPORT ===");
                txt.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                txt.AppendLine(new string('-', 135));
                txt.AppendLine($"{"ID",-4} {"Type",-13} {"Brand",-10} {"Model",-18} {"Employee",-18} {"Office",-18} {"Local Price",-15} {"Next Maint.",-13} {"Status",-12}");
                txt.AppendLine(new string('-', 135));
                foreach (var a in assets)
                {
                    string status = GetLifecycleStatus(a.PurchaseDate, out _);
                    string localPriceStr = $"{a.LocalPrice:N2} {a.CurrencyCode}";
                    string nextMaintStr = a.NextMaintenanceDate?.ToString("yyyy-MM-dd") ?? "-";
                    txt.AppendLine($"{a.Id,-4} {a.AssetType,-13} {a.Brand,-10} {a.Model,-18} {a.Employee?.FullName ?? "-",-18} {a.Office?.Name ?? "-",-18} {localPriceStr,-15} {nextMaintStr,-13} {status,-12}");
                }
                await File.WriteAllTextAsync(fullPath, txt.ToString(), Encoding.UTF8);
                break;
        }
        return fullPath;
    }
    // Read all software licenses with their installed assets (Many-to-Many N:M)
    public async Task<List<SoftwareLicense>> GetAllSoftwareLicensesAsync()
    {
        return await _context.SoftwareLicenses
            .Include(s => s.Assets)
                .ThenInclude(a => a.Employee)
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    // Assign an existing software license to an asset (Many-to-Many N:M)
    public async Task<bool> AssignSoftwareToAssetAsync(int assetId, int licenseId)
    {
        var asset = await _context.Assets
            .Include(a => a.SoftwareLicenses)
            .FirstOrDefaultAsync(a => a.Id == assetId);
        var license = await _context.SoftwareLicenses.FindAsync(licenseId);

        if (asset is null || license is null)
            return false;

        if (!asset.SoftwareLicenses.Any(s => s.Id == licenseId))
        {
            asset.SoftwareLicenses.Add(license);
            await _context.SaveChangesAsync();
        }
        return true;
    }

}