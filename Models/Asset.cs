using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAssetTrackingEF.Models;

public abstract class Asset
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal PriceUSD { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime WarrantyExpirationDate { get; set; }
    //
    // Level 5: Maintenance Tracking properties
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public string? MaintenanceNotes { get; set; }
    // Foreign key to Employees table (Normalized 3NF: Asset -> Employee -> Office)
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    // Many-to-Many (N:M) relationship: One asset can have multiple software licenses installed
    public List<SoftwareLicense> SoftwareLicenses { get; set; } = [];


    [NotMapped]
    public Office? Office => Employee?.Office;

    [NotMapped]
    public abstract string AssetCategory { get; }

    [NotMapped]
    public abstract string AssetType { get; }

    // Automatic currency conversion via Employee's Office
    [NotMapped]
    public decimal LocalPrice => Office is null
        ? PriceUSD
        : Math.Round(PriceUSD * Office.ExchangeRateToUsd, 2);

    [NotMapped]
    public string CurrencyCode => Office?.Currency ?? "USD";
}
