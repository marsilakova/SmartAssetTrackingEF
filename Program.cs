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
            PrintBanner("SMART ASSET TRACKING SYSTEM (EF Core - Level 5)");

            PrintMenuOption("1", "View All Assets (Sorted & Lifecycle Color-Coded)");
            PrintMenuOption("2", "Add New Asset (Create)");
            PrintMenuOption("3", "Update / Reassign Asset (Update)");
            PrintMenuOption("4", "Delete Asset (Delete)");
            PrintMenuOption("5", "Office Reports & Currency Totals (Level 3)");
            PrintMenuOption("6", "Employees & Offices (View / Search / Add)");
            PrintMenuOption("7", "Search & Filter Assets (Level 4)");
            //PrintMenuOption("8", "Maintenance Tracking & Due Soon Alerts (Level 5)");
            PrintMenuOption("8", "Maintenance & Software Licenses (N:M - Level 5)");

            PrintMenuOption("9", "Dashboard & LINQ Statistics (Level 5)");
            PrintMenuOption("10", "Export Report (TXT / CSV / JSON)");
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
                        await HandleEmployeesAndOfficesMenuAsync(assetService);
                        break;
                    case "7":
                        await HandleSearchAndFilterMenuAsync(assetService);
                        break;
                    case "8":
                        await HandleMaintenanceMenuAsync(assetService);
                        break;
                    case "9":
                        await HandleDashboardAsync(assetService);
                        break;
                    case "10":
                        await HandleExportReportAsync(assetService);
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

    // UI Helper methods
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

    // Option 1: Display formatted & lifecycle color-coded asset table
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

    // Option 2: Create new asset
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

    // Option 3: Update or reassign existing asset
    private static async Task HandleUpdateAssetAsync(AssetService service)
    {
        var allAssets = await service.GetAllAssetsSortedAsync();
        DisplayAssetsTable(allAssets, "SELECT ASSET TO UPDATE / REASSIGN");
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
        string empStr = ReadLine($"Reassign to Employee ID [{asset.EmployeeId}]: ").Trim();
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
    // Option 4: Delete asset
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
    // Option 5: Office reports with color-coded offices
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
    // Option 6: Combined Employees & Offices Management (Level 3 & Level 5)
    private static async Task HandleEmployeesAndOfficesMenuAsync(AssetService service)
    {
        PrintSectionHeader("EMPLOYEES & OFFICES MANAGEMENT");
        Console.WriteLine("1. View All Employees & Assigned Assets");
        Console.WriteLine("2. Search Employee (Name / Department / Email / Office)");
        Console.WriteLine("3. Add New Employee");
        Console.WriteLine("4. Add New Office");
        string subChoice = ReadLine("Choice (1-4): ").Trim();
        switch (subChoice)
        {
            case "1":
                DisplayEmployeesTable(await service.GetAllEmployeesAsync(), "ALL EMPLOYEES & ASSIGNED ASSETS");
                break;
            case "2":
                string term = ReadRequired("Enter search keyword: ");
                DisplayEmployeesTable(await service.SearchEmployeesAsync(term), $"EMPLOYEE SEARCH: '{term}'");
                break;
            case "3":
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
                break;
            case "4":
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
                break;
            default:
                PrintError("Invalid option.");
                break;
        }
    }
    //private static void DisplayEmployeesTable(List<Employee> employees, string title)
    //{
    //    PrintSectionHeader($"{title} ({employees.Count} people)");
    //    if (employees.Count == 0)
    //    {
    //        Console.WriteLine("No employees found.");
    //        return;
    //    }
    //    const int width = 128;
    //    Console.ForegroundColor = ConsoleColor.DarkCyan;
    //    Console.WriteLine(new string('-', width));
    //    Console.ForegroundColor = ConsoleColor.White;
    //    Console.WriteLine($"{"ID",-4} {"Full Name",-20} {"Department",-14} {"Email",-22} {"Office",-18} {"Assets",-8} {"Total Value (Local)",-20}");
    //    Console.ForegroundColor = ConsoleColor.DarkCyan;
    //    Console.WriteLine(new string('-', width));
    //    Console.ResetColor();
    //    foreach (var emp in employees)
    //    {
    //        int assetCount = emp.AssignedAssets.Count;
    //        decimal totalUsd = emp.AssignedAssets.Sum(a => a.PriceUSD);
    //        decimal rate = emp.Office?.ExchangeRateToUsd ?? 1.0m;
    //        string currency = emp.Office?.Currency ?? "USD";
    //        decimal totalLocal = Math.Round(totalUsd * rate, 2);
    //        string localStr = $"{totalLocal:N2} {currency}";
    //        Console.Write($"{emp.Id,-4} {emp.FullName,-20} {emp.Department,-14} {emp.Email,-22} ");
    //        Console.ForegroundColor = GetOfficeColor(emp.Office?.Country);
    //        Console.Write($"{emp.Office?.Name ?? "N/A",-18} ");
    //        Console.ResetColor();
    //        Console.WriteLine($"{assetCount,-8} {localStr,-20}");
    //    }
    //    Console.ForegroundColor = ConsoleColor.DarkCyan;
    //    Console.WriteLine(new string('-', width));
    //    Console.ResetColor();
    //}

    private static void DisplayEmployeesTable(List<Employee> employees, string title)
    {
        PrintSectionHeader($"{title} ({employees.Count} people)");
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
            return;
        }

        const int width = 140;
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"{"ID",-4} {"Full Name",-20} {"Badge (1:1)",-13} {"Department",-14} {"Email",-22} {"Office",-18} {"Assets",-8} {"Total Value (Local)",-20}");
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
            string badgeStr = emp.AccessBadge?.BadgeNumber ?? "No Badge";

            Console.Write($"{emp.Id,-4} {emp.FullName,-20} ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{badgeStr,-13} ");
            Console.ResetColor();
            Console.Write($"{emp.Department,-14} {emp.Email,-22} ");
            Console.ForegroundColor = GetOfficeColor(emp.Office?.Country);
            Console.Write($"{emp.Office?.Name ?? "N/A",-18} ");
            Console.ResetColor();
            Console.WriteLine($"{assetCount,-8} {localStr,-20}");
        }

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ResetColor();
    }

    //// Option 7: Combined Search & Filter Assets (Level 4)
    private static async Task HandleSearchAndFilterMenuAsync(AssetService service)
    {
        PrintSectionHeader("SEARCH & FILTER ASSETS");
        Console.WriteLine("1. Search by Keyword (Brand / Model / Office / Employee / Year)");
        Console.WriteLine("2. Filter: Show Only Expired Assets");
        Console.WriteLine("3. Filter: Show Only Computers");
        Console.WriteLine("4. Filter: Show Only Mobile Devices");
        Console.WriteLine("5. Filter: Show Assets by Office");
        string choice = ReadLine("Choice (1-5): ").Trim();
        switch (choice)
        {
            case "1":
                string term = ReadRequired("Enter search keyword: ");
                DisplayAssetsTable(await service.SearchAssetsAsync(term), $"SEARCH RESULTS FOR '{term}'");
                break;
            case "2":
                DisplayAssetsTable(await service.FilterAssetsAsync("expired"), "EXPIRED ASSETS");
                break;
            case "3":
                DisplayAssetsTable(await service.FilterAssetsAsync("computers"), "COMPUTERS ONLY");
                break;
            case "4":
                DisplayAssetsTable(await service.FilterAssetsAsync("mobile"), "MOBILE DEVICES ONLY");
                break;
            case "5":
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
                PrintError("Invalid option.");
                break;
        }
    }
    // Option 8: Maintenance Tracking (Level 5)
    //private static async Task HandleMaintenanceMenuAsync(AssetService service)
    //{
    //    PrintSectionHeader("MAINTENANCE TRACKING & ALERTS (LEVEL 5)");
    //    Console.WriteLine("1. View Maintenance Schedule for All Assets");
    //    Console.WriteLine("2. View Assets Due Soon (Overdue or Within 30 Days)");
    //    Console.WriteLine("3. Log / Update Maintenance for an Asset");
    //    Console.WriteLine("4. View Software Licenses & Installed Devices (Many-to-Many)");
    //    Console.WriteLine("5. Assign Software License to an Asset (Many-to-Many)");
    //    string choice = ReadLine("Choice (1-3): ").Trim();
    //    switch (choice)
    //    {
    //        case "1":
    //            DisplayMaintenanceTable(await service.GetAllAssetsSortedAsync(), "ALL ASSETS MAINTENANCE SCHEDULE");
    //            break;
    //        case "2":
    //            DisplayMaintenanceTable(await service.GetMaintenanceDueSoonAsync(), "ASSETS WITH MAINTENANCE DUE SOON");
    //            break;
    //        case "3":
    //            var assets = await service.GetAllAssetsSortedAsync();
    //            DisplayMaintenanceTable(assets, "SELECT ASSET TO LOG MAINTENANCE");
    //            int assetId = ReadInt("Enter Asset ID: ");
    //            if (!assets.Any(a => a.Id == assetId))
    //            {
    //                PrintError("Asset ID not found.");
    //                return;
    //            }
    //            DateTime lastDate = ReadDate("Enter Last Maintenance Date (yyyy-MM-dd): ");
    //            DateTime nextDate = ReadDate("Enter Next Maintenance Date (yyyy-MM-dd): ");
    //            string notes = ReadRequired("Enter Maintenance Notes: ");
    //            await service.UpdateMaintenanceAsync(assetId, lastDate, nextDate, notes);
    //            PrintSuccess("Maintenance record updated!");
    //            break;
    //        default:
    //            PrintError("Invalid option.");
    //            break;
    //    }
    //}
    private static async Task HandleMaintenanceMenuAsync(AssetService service)
    {
        PrintSectionHeader("MAINTENANCE & SOFTWARE LICENSES (N:M)");
        Console.WriteLine("1. View Maintenance Schedule for All Assets");
        Console.WriteLine("2. View Assets Due Soon (Overdue or Within 30 Days)");
        Console.WriteLine("3. Log / Update Maintenance for an Asset");
        Console.WriteLine("4. View Software Licenses & Installed Devices (Many-to-Many)");
        Console.WriteLine("5. Assign Software License to an Asset (Many-to-Many)");
        string choice = ReadLine("Choice (1-5): ").Trim();

        switch (choice)
        {
            case "1":
                DisplayMaintenanceTable(await service.GetAllAssetsSortedAsync(), "ALL ASSETS MAINTENANCE SCHEDULE");
                break;
            case "2":
                DisplayMaintenanceTable(await service.GetMaintenanceDueSoonAsync(), "ASSETS WITH MAINTENANCE DUE SOON");
                break;
            case "3":
                var assets = await service.GetAllAssetsSortedAsync();
                DisplayMaintenanceTable(assets, "SELECT ASSET TO LOG MAINTENANCE");
                int assetId = ReadInt("Enter Asset ID: ");
                if (!assets.Any(a => a.Id == assetId))
                {
                    PrintError("Asset ID not found.");
                    return;
                }
                DateTime lastDate = ReadDate("Enter Last Maintenance Date (yyyy-MM-dd): ");
                DateTime nextDate = ReadDate("Enter Next Maintenance Date (yyyy-MM-dd): ");
                string notes = ReadRequired("Enter Maintenance Notes: ");

                await service.UpdateMaintenanceAsync(assetId, lastDate, nextDate, notes);
                PrintSuccess("Maintenance record updated!");
                break;
            case "4":
                var licenses = await service.GetAllSoftwareLicensesAsync();
                PrintSectionHeader($"SOFTWARE LICENSES & INSTALLED DEVICES ({licenses.Count} licenses)");
                foreach (var lic in licenses)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\n■ [{lic.Id}] {lic.Name} ({lic.Vendor}) — ${lic.AnnualCostUsd:N2}/yr | Installed on {lic.Assets.Count} devices:");
                    Console.ResetColor();
                    foreach (var a in lic.Assets)
                    {
                        Console.WriteLine($"    • Asset #{a.Id}: {a.Brand} {a.Model} (Owner: {a.Employee?.FullName ?? "Unassigned"})");
                    }
                }
                break;
            case "5":
                var allAssets = await service.GetAllAssetsSortedAsync();
                DisplayAssetsTable(allAssets, "SELECT ASSET");
                int targetAssetId = ReadInt("Enter Asset ID: ");
                var allLicenses = await service.GetAllSoftwareLicensesAsync();
                foreach (var lic in allLicenses)
                {
                    Console.WriteLine($"  ID: {lic.Id} | {lic.Name} ({lic.Vendor})");
                }
                int targetLicId = ReadInt("Enter Software License ID to assign: ");
                if (await service.AssignSoftwareToAssetAsync(targetAssetId, targetLicId))
                    PrintSuccess("Software license assigned to asset (Many-to-Many)!");
                else
                    PrintError("Invalid Asset ID or License ID.");
                break;
            default:
                PrintError("Invalid option.");
                break;
        }
    }

    private static void DisplayMaintenanceTable(List<Asset> assets, string title)
    {
        PrintSectionHeader($"{title} ({assets.Count} items)");
        if (assets.Count == 0)
        {
            Console.WriteLine("No maintenance records found.");
            return;
        }
        const int width = 135;
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"{"ID",-4} {"Asset",-24} {"Owner",-18} {"Last Maint.",-13} {"Next Maint.",-13} {"Alert",-22} {"Notes",-35}");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ResetColor();
        DateTime threshold = DateTime.Today.AddDays(30);
        foreach (var a in assets)
        {
            bool isDueSoon = a.NextMaintenanceDate.HasValue && a.NextMaintenanceDate.Value.Date <= threshold;
            string alertText = !a.NextMaintenanceDate.HasValue
            ? "NOT SCHEDULED"
            : isDueSoon ? "MAINTENANCE DUE SOON" : "OK";
            if (isDueSoon)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            string assetName = $"{a.Brand} {a.Model}";
            string lastStr = a.LastMaintenanceDate?.ToString("yyyy-MM-dd") ?? "-";
            string nextStr = a.NextMaintenanceDate?.ToString("yyyy-MM-dd") ?? "-";
            string notes = a.MaintenanceNotes ?? "-";
            Console.WriteLine($"{a.Id,-4} {assetName,-24} {a.Employee?.FullName ?? "-",-18} {lastStr,-13} {nextStr,-13} {alertText,-22} {notes,-35}");
            Console.ResetColor();
        }
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(new string('-', width));
        Console.ResetColor();
    }
    // Option 9: Dashboard & LINQ Statistics (Level 5)
    private static async Task HandleDashboardAsync(AssetService service)
    {
        var stats = await service.GetDashboardStatsAsync();
        PrintBanner("ENTERPRISE ASSET DASHBOARD & LINQ STATISTICS");
        Console.WriteLine();
        PrintStatCard("Total Number of Assets:", $"{stats.TotalAssets} devices", ConsoleColor.Cyan);
        PrintStatCard("Total Number of Employees:", $"{stats.TotalEmployees} people", ConsoleColor.Green);
        PrintStatCard("Total Company Asset Value:", $"${stats.TotalCompanyValueUsd:N2} USD", ConsoleColor.Yellow);
        PrintStatCard("Assets Assigned to Employees:", $"{stats.AssignedAssetsCount} / {stats.TotalAssets} assigned", ConsoleColor.Blue);
        PrintStatCard("Assets Close to Expiration (<6m):", $"{stats.ExpiringSoonCount} devices", stats.ExpiringSoonCount > 0 ? ConsoleColor.Red : ConsoleColor.Green);
        PrintStatCard("Most Commonly Used Asset Type:", $"{stats.MostCommonAssetType} ({stats.MostCommonAssetTypeCount} units)", ConsoleColor.Magenta);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=================================================================");
        Console.ResetColor();
    }
    private static void PrintStatCard(string label, string value, ConsoleColor valueColor)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"  • {label,-36} ");
        Console.ForegroundColor = valueColor;
        Console.WriteLine(value);
        Console.ResetColor();
    }
    // Option 10: Export report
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
