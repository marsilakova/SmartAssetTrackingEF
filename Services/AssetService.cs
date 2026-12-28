using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SmartAssetTrackingEF.Data;
using SmartAssetTrackingEF.Models;

namespace SmartAssetTrackingEF.Services;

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

    //// Read all employees with their office
    //public async Task<List<Employee>> GetAllEmployeesAsync()
    //{
    //    return await _context.Employees
    //        .Include(e => e.Office)
    //        .OrderBy(e => e.Id)
    //        .ToListAsync();
    //}

    // Read all employees with their office and assigned assets
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _context.Employees
            .Include(e => e.Office)
            .Include(e => e.AssignedAssets)
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    // Create a new employee
    public async Task AddEmployeeAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }

    // Read all assets sorted by category first, then by purchase date (Level 2)
    public async Task<List<Asset>> GetAllAssetsSortedAsync()
    {
        var assets = await _context.Assets
            .Include(a => a.Employee)
                .ThenInclude(e => e!.Office)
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

    // Update an existing asset (Level 2)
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

    // Export reports to TXT, CSV, and JSON files (Level 4)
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
                csv.AppendLine("Id,Category,Type,Brand,Model,SerialNumber,Employee,Office,Country,PurchaseDate,WarrantyExpiration,PriceUSD,LocalPrice,Currency,Status");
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
                txt.AppendLine(new string('-', 125));
                txt.AppendLine($"{"ID",-4} {"Category",-15} {"Type",-13} {"Brand",-10} {"Model",-18} {"Employee",-18} {"Office",-18} {"Local Price",-15} {"Status",-12}");
                txt.AppendLine(new string('-', 125));
                foreach (var a in assets)
                {
                    string status = GetLifecycleStatus(a.PurchaseDate, out _);
                    string localPriceStr = $"{a.LocalPrice:N2} {a.CurrencyCode}";
                    txt.AppendLine($"{a.Id,-4} {a.AssetCategory,-15} {a.AssetType,-13} {a.Brand,-10} {a.Model,-18} {a.Employee?.FullName ?? "-",-18} {a.Office?.Name ?? "-",-18} {localPriceStr,-15} {status,-12}");
                }
                await File.WriteAllTextAsync(fullPath, txt.ToString(), Encoding.UTF8);
                break;
        }

        return fullPath;
    }
}
