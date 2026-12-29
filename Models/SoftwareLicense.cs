namespace SmartAssetTrackingEF.Models;

public class SoftwareLicense
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;       // e.g. "Microsoft 365 Business"
    public string Vendor { get; set; } = string.Empty;     // e.g. "Microsoft"
    public decimal AnnualCostUsd { get; set; }

    // Many-to-Many (N:M) relationship: One software license can be installed on many assets
    public List<Asset> Assets { get; set; } = [];
}
