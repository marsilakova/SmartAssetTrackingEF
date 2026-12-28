using System.Globalization;
using System.Text;
using SmartAssetTrackingEF.Data;
using SmartAssetTrackingEF.Models;
using SmartAssetTrackingEF.Services;

namespace SmartAssetTrackingEF;

internal static class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        using var dbContext = new AppDbContext();
        var assetService = new AssetService(dbContext);

        while (true)
        {
            Console.Clear();
            PrintBanner("SMART ASSET TRACKING SYSTEM (EF Core - Level 4)");

            PrintMenuOption("1", "View All Assets (Sorted & Lifecycle Color-Coded)");
            PrintMenuOption("2", "Add New Asset (Create)");
            PrintMenuOption("3", "Update Existing Asset (Update)");
            PrintMenuOption("4", "Delete Asset (Delete)");
            PrintMenuOption("5", "View Office Reports & Currency Totals (Color-Coded Offices)");
            PrintMenuOption("6", "Add New Office or Employee");
            PrintMenuOption("7", "Search Assets (Brand / Model / Office / Employee / Year)");
            PrintMenuOption("8", "Filter Assets (Expired / Computers / Mobile / By Office)");
            PrintMenuOption("9", "Export Report (TXT / CSV / JSON)");
            PrintMenuOption("10", "View All Employees & Assigned Assets");
            PrintMenuOption("0", "Exit", ConsoleColor.DarkGray);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================================");
            Console.ResetColor();

            string choice = ReadLine("\nSelect an option: ").Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        var allAssets = await assetService.GetAllAssetsSortedAsync();
                        DisplayAssetsTable(allAssets, "ALL ASSETS (SORTED BY CATEGORY & PURCHASE DATE)");
                        break;
                    case "2":
                        await HandleAddAssetAsync(assetService);
                        break;
                    case "3":
                        await HandleUpdateAssetAsync(assetService);
                        break;
                    case "4":
                        await HandleDeleteAssetAsync(assetService);
                        break;
                    case "5":
                        await HandleOfficeReportsAsync(assetService);
                        break;
                    case "6":
                        await HandleAddOfficeOrEmployeeAsync(assetService);
                        break;
                    case "7":
                        await HandleSearchAssetsAsync(assetService);
                        break;
                    case "8":
                        await HandleFilterAssetsAsync(assetService);
                        break;
                    case "9":
                        await HandleExportReportAsync(assetService);
                        break;
                    case "10":
                        await HandleViewEmployeesAsync(assetService);
                        break;
                    case "0":
                        PrintSuccess("Exiting application. Goodbye!");
                        return;
                    default:
                        PrintError("Invalid option. Please enter a number from 0 to 10.");
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintError($"An unexpected error occurred: {ex.Message}");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ResetColor();
            Console.ReadLine();
        }
    }

    // Assign a distinct signature color to each office
    private static ConsoleColor GetOfficeColor(string? countryOrOffice)
    {
        if (string.IsNullOrWhiteSpace(countryOrOffice))
            return ConsoleColor.White;

        string key = countryOrOffice.ToLower();
        if (key.Contains("sweden") || key.Contains("stockholm")) return ConsoleColor.Blue;
        if (key.Contains("usa") || key.Contains("new york")) return ConsoleColor.Green;
        if (key.Contains("germany") || key.Contains("berlin")) return ConsoleColor.Cyan;
        if (key.Contains("turkey") || key.Contains("istanbul")) return ConsoleColor.Magenta;

        return ConsoleColor.DarkYellow;
    }

    // UI Helper methods for colorful console output
    private static void PrintBanner(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=================================================================");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"       {title}");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=================================================================");
        Console.ResetColor();
    }

    private static void PrintSectionHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n>>> {title} <<<");
        Console.ResetColor();
    }

    private static void PrintMenuOption(string key, string description, ConsoleColor keyColor = ConsoleColor.Yellow)
    {
        Console.ForegroundColor = keyColor;
        Console.Write($"  [{key,2}] ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(description);
        Console.ResetColor();
    }

    private static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n[Success] {message}");
        Console.ResetColor();
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[Error] {message}");
        Console.ResetColor();
    }

    // Display formatted & lifecycle color-coded asset table (Level 2 & 3)
    private static void DisplayAssetsTable(List<Asset> assets, string title)
    {
        PrintSectionHeader($"{title} ({assets.Count} items)");
        if (assets.Count == 0)
        {
            Console.WriteLine("No assets found.");
            return;
        }

        const int tableWidth = 135;
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', tableWidth));
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(
            $"{"ID",-4} {"Category",-15} {"Type",-13} {"Brand",-10} {"Model",-18} " +
            $"{"Employee",-17} {"Office",-17} {"Local Price",-15} {"Purchased",-12} {"Status",-12}");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', tableWidth));
        Console.ResetColor();

        foreach (var asset in assets)
        {
            string status = AssetService.GetLifecycleStatus(asset.PurchaseDate, out ConsoleColor? color);

            if (color.HasValue)
            {
                Console.ForegroundColor = color.Value;
            }

            string localPrice = $"{asset.LocalPrice:N2} {asset.CurrencyCode}";
            string employeeName = asset.Employee?.FullName ?? "Unassigned";
            string officeName = asset.Office?.Name ?? "N/A";

            Console.WriteLine(
                $"{asset.Id,-4} {asset.AssetCategory,-15} {asset.AssetType,-13} {asset.Brand,-10} {asset.Model,-18} " +
                $"{employeeName,-17} {officeName,-17} {localPrice,-15} {asset.PurchaseDate,-12:yyyy-MM-dd} {status,-12}");

            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', tableWidth));
        Console.ResetColor();
    }

    // Option 10: View all employees with color-coded offices
    private static async Task HandleViewEmployeesAsync(AssetService service)
    {
        var employees = await service.GetAllEmployeesAsync();
        PrintSectionHeader($"ALL EMPLOYEES & ASSIGNED ASSETS ({employees.Count} people)");

        const int width = 120;
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"{"ID",-4} {"Full Name",-20} {"Department",-14} {"Office",-19} {"Assets",-8} {"Total Value (Local)",-21} {"Total (USD)",-12}");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ResetColor();

        foreach (var emp in employees)
        {
            int assetCount = emp.AssignedAssets.Count;
            decimal totalUsd = emp.AssignedAssets.Sum(a => a.PriceUSD);
            decimal rate = emp.Office?.ExchangeRateToUsd ?? 1.0m;
            string currency = emp.Office?.Currency ?? "USD";
            decimal totalLocal = Math.Round(totalUsd * rate, 2);

            string localStr = $"{totalLocal:N2} {currency}";
            string usdStr = $"${totalUsd:N2}";

            Console.Write($"{emp.Id,-4} {emp.FullName,-20} {emp.Department,-14} ");

            // Highlight each office in its own signature color
            Console.ForegroundColor = GetOfficeColor(emp.Office?.Country);
            Console.Write($"{emp.Office?.Name ?? "N/A",-19} ");
            Console.ResetColor();

            Console.WriteLine($"{assetCount,-8} {localStr,-21} {usdStr,-12}");
        }

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ResetColor();
    }

    // Create new asset
    private static async Task HandleAddAssetAsync(AssetService service)
    {
        PrintSectionHeader("ADD NEW ASSET");
        Console.WriteLine("Select Asset Type: 1. Laptop | 2. Desktop | 3. Mobile Phone | 4. Tablet");
        string typeChoice = ReadLine("Choice (1-4): ").Trim();
        Asset? newAsset = typeChoice switch
        {
            "1" => new Laptop(),
            "2" => new DesktopComputer(),
            "3" => new MobilePhone(),
            "4" => new Tablet(),
            _ => null
        };
        if (newAsset is null)
        {
            PrintError("Invalid asset type selected.");
            return;
        }
        var employees = await service.GetAllEmployeesAsync();
        if (employees.Count == 0)
        {
            PrintError("No employees found. Please add an employee first.");
            return;
        }
        Console.WriteLine("\nAvailable Employees:");
        foreach (var emp in employees)
        {
            Console.Write($"  ID: {emp.Id} | {emp.FullName} ({emp.Department}) - ");
            Console.ForegroundColor = GetOfficeColor(emp.Office?.Country);
            Console.WriteLine($"{emp.Office?.Name} [{emp.Office?.Currency}]");
            Console.ResetColor();
        }
        int employeeId = ReadInt("Enter Employee ID to assign this asset: ");
        if (!employees.Any(e => e.Id == employeeId))
        {
            PrintError("Employee ID does not exist.");
            return;
        }
        newAsset.Brand = ReadRequired("Enter Brand: ");
        newAsset.Model = ReadRequired("Enter Model: ");
        newAsset.SerialNumber = ReadRequired("Enter Serial Number: ");
        newAsset.PurchaseDate = ReadDate("Enter Purchase Date (yyyy-MM-dd): ");
        newAsset.WarrantyExpirationDate = ReadDate("Enter Warranty Expiration Date (yyyy-MM-dd): ");
        newAsset.PriceUSD = ReadDecimal("Enter Purchase Price (USD): ");
        newAsset.EmployeeId = employeeId;
        await service.AddAssetAsync(newAsset);
        PrintSuccess("Asset added and saved to database!");
    }
    // Update existing asset
    private static async Task HandleUpdateAssetAsync(AssetService service)
    {
        var allAssets = await service.GetAllAssetsSortedAsync();
        DisplayAssetsTable(allAssets, "SELECT ASSET TO UPDATE");
        int id = ReadInt("Enter Asset ID to update: ");
        var asset = await service.GetAssetByIdAsync(id);
        if (asset is null)
        {
            PrintError($"Asset with ID {id} not found.");
            return;
        }
        Console.WriteLine($"Updating: {asset.Brand} {asset.Model} (Leave blank to keep current value)");
        string brand = ReadLine($"Brand [{asset.Brand}]: ").Trim();
        if (!string.IsNullOrEmpty(brand)) asset.Brand = brand;
        string model = ReadLine($"Model [{asset.Model}]: ").Trim();
        if (!string.IsNullOrEmpty(model)) asset.Model = model;
        string serial = ReadLine($"Serial Number [{asset.SerialNumber}]: ").Trim();
        if (!string.IsNullOrEmpty(serial)) asset.SerialNumber = serial;
        string priceStr = ReadLine($"Price USD [{asset.PriceUSD}]: ").Trim();
        if (!string.IsNullOrEmpty(priceStr) &&
        decimal.TryParse(priceStr, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal newPrice) &&
        newPrice >= 0)
        {
            asset.PriceUSD = newPrice;
        }
        string empStr = ReadLine($"Employee ID [{asset.EmployeeId}]: ").Trim();
        if (!string.IsNullOrEmpty(empStr) && int.TryParse(empStr, out int newEmpId))
        {
            var employees = await service.GetAllEmployeesAsync();
            if (employees.Any(e => e.Id == newEmpId))
            {
                asset.EmployeeId = newEmpId;
            }
            else
            {
                PrintError("Employee ID not found, keeping previous employee.");
            }
        }
        await service.UpdateAssetAsync(asset);
        PrintSuccess("Asset updated in database!");
    }
    // Delete asset
    private static async Task HandleDeleteAssetAsync(AssetService service)
    {
        var allAssets = await service.GetAllAssetsSortedAsync();
        DisplayAssetsTable(allAssets, "SELECT ASSET TO DELETE");
        int id = ReadInt("Enter Asset ID to delete: ");
        string confirm = ReadLine($"Are you sure you want to delete Asset ID {id}? (y/n): ").Trim();
        if (!confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }
        bool deleted = await service.DeleteAssetAsync(id);
        if (deleted)
            PrintSuccess("Asset deleted from database.");
        else
            PrintError($"Asset with ID {id} not found.");
    }
    // Level 3: Office reports with each office highlighted in its own color
    private static async Task HandleOfficeReportsAsync(AssetService service)
    {
        var offices = await service.GetAllOfficesAsync();
        PrintBanner("OFFICE REPORTS & CURRENCY TOTALS");
        foreach (var office in offices)
        {
            var officeAssets = office.Employees
            .SelectMany(e => e.AssignedAssets)
            .ToList();
            decimal totalLocalValue = officeAssets.Sum(a => Math.Round(a.PriceUSD * office.ExchangeRateToUsd, 2));
            decimal totalUsdValue = officeAssets.Sum(a => a.PriceUSD);
            Console.ForegroundColor = GetOfficeColor(office.Country);
            Console.WriteLine($"\n■ {office.Name.ToUpper()} ({office.Country} | Currency: {office.Currency}, Rate: {office.ExchangeRateToUsd})");
            Console.ResetColor();
            Console.WriteLine($"  Employees: {office.Employees.Count} | Total Assets: {officeAssets.Count}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Total Office Value: {totalLocalValue:N2} {office.Currency} (${totalUsdValue:N2} USD)");
            Console.ResetColor();
            foreach (var a in officeAssets)
            {
                decimal localPrice = Math.Round(a.PriceUSD * office.ExchangeRateToUsd, 2);
                string status = AssetService.GetLifecycleStatus(a.PurchaseDate, out _);
                Console.WriteLine($"    • [{a.Id}] {a.AssetType}: {a.Brand} {a.Model} | {localPrice:N2} {office.Currency} | Owner: {a.Employee?.FullName} | Status: {status}");
            }
        }
    }
    // Add a new Office or Employee
    private static async Task HandleAddOfficeOrEmployeeAsync(AssetService service)
    {
        PrintSectionHeader("ADD NEW OFFICE OR EMPLOYEE");
        Console.WriteLine("1. Add New Office | 2. Add New Employee");
        string subChoice = ReadLine("Choice (1-2): ").Trim();
        if (subChoice == "1")
        {
            var office = new Office
            {
                Name = ReadRequired("Office Name (e.g. London Office): "),
                Country = ReadRequired("Country (e.g. UK): "),
                Currency = ReadRequired("Currency Code (e.g. GBP): ").ToUpper(),
                CurrencySymbol = ReadRequired("Currency Symbol (e.g. £): "),
                ExchangeRateToUsd = ReadDecimal("Exchange Rate (1 USD = ? Local Currency): ")
            };
            await service.AddOfficeAsync(office);
            PrintSuccess("New office added!");
        }
        else if (subChoice == "2")
        {
            var offices = await service.GetAllOfficesAsync();
            foreach (var o in offices)
            {
                Console.ForegroundColor = GetOfficeColor(o.Country);
                Console.WriteLine($"  ID: {o.Id} | {o.Name} ({o.Country})");
                Console.ResetColor();
            }
            int officeId = ReadInt("Enter Office ID for the new employee: ");
            if (!offices.Any(o => o.Id == officeId))
            {
                PrintError("Office ID not found.");
                return;
            }
            var employee = new Employee
            {
                FullName = ReadRequired("Employee Full Name: "),
                Department = ReadRequired("Department (e.g. IT, HR, Sales): "),
                Email = ReadRequired("Email: "),
                OfficeId = officeId
            };
            await service.AddEmployeeAsync(employee);
            PrintSuccess("New employee added!");
        }
        else
        {
            PrintError("Invalid option.");
        }
    }
    // Level 4: Search assets
    private static async Task HandleSearchAssetsAsync(AssetService service)
    {
        string term = ReadRequired("\nEnter search keyword (brand, model, office, employee, or year): ");
        var results = await service.SearchAssetsAsync(term);
        DisplayAssetsTable(results, $"SEARCH RESULTS FOR '{term}'");
    }
    // Level 4: Filter assets
    private static async Task HandleFilterAssetsAsync(AssetService service)
    {
        PrintSectionHeader("FILTER ASSETS");
        Console.WriteLine("1. Show Only Expired Assets");
        Console.WriteLine("2. Show Only Computers");
        Console.WriteLine("3. Show Only Mobile Devices");
        Console.WriteLine("4. Show Assets by Office");
        string filterChoice = ReadLine("Choice (1-4): ").Trim();
        switch (filterChoice)
        {
            case "1":
                DisplayAssetsTable(await service.FilterAssetsAsync("expired"), "EXPIRED ASSETS");
                break;
            case "2":
                DisplayAssetsTable(await service.FilterAssetsAsync("computers"), "COMPUTERS ONLY");
                break;
            case "3":
                DisplayAssetsTable(await service.FilterAssetsAsync("mobile"), "MOBILE DEVICES ONLY");
                break;
            case "4":
                var offices = await service.GetAllOfficesAsync();
                foreach (var o in offices)
                {
                    Console.ForegroundColor = GetOfficeColor(o.Country);
                    Console.WriteLine($"  ID: {o.Id} | {o.Name} ({o.Country})");
                    Console.ResetColor();
                }
                int officeId = ReadInt("Enter Office ID: ");
                DisplayAssetsTable(await service.FilterAssetsAsync("office", officeId), $"ASSETS IN OFFICE ID {officeId}");
                break;
            default:
                PrintError("Invalid filter option.");
                break;
        }
    }
    // Level 4: Export report
    private static async Task HandleExportReportAsync(AssetService service)
    {
        PrintSectionHeader("EXPORT REPORT");
        Console.WriteLine("1. TXT file | 2. CSV file (Excel) | 3. JSON file");
        string choice = ReadLine("Select format (1-3): ").Trim();
        string format = choice switch
        {
            "1" => "txt",
            "2" => "csv",
            "3" => "json",
            _ => string.Empty
        };
        if (string.IsNullOrEmpty(format))
        {
            PrintError("Invalid format choice.");
            return;
        }
        string filePath = await service.ExportReportAsync(format);
        PrintSuccess($"Report exported to:\n{filePath}");
    }
    // Input validation helpers
    private static string ReadLine(string prompt)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(prompt);
        Console.ResetColor();
        return Console.ReadLine() ?? string.Empty;
    }
    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            string value = ReadLine(prompt).Trim();
            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }
            PrintError("Input cannot be empty. Please try again.");
        }
    }
    private static int ReadInt(string prompt)
    {
        while (true)
        {
            string value = ReadLine(prompt).Trim();
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            PrintError("Invalid number. Please enter a valid integer.");
        }
    }
    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string value = ReadLine(prompt).Trim().Replace(',', '.');
            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal result) && result >= 0)
            {
                return result;
            }
            PrintError("Invalid amount. Please enter a non-negative number.");
        }
    }
    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            string value = ReadLine(prompt).Trim();
            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            PrintError("Invalid date format. Please use YYYY-MM-DD (e.g. 2025-05-20).");
        }
    }
}
