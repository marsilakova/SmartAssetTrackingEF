namespace SmartAssetTrackingEF.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // 1:N relationship with Office (Each employee belongs to one office)
    public int OfficeId { get; set; }
    public Office? Office { get; set; }
    //
    // 1:1 relationship with AccessBadge (Each employee has one security badge)
    public AccessBadge? AccessBadge { get; set; }

    // 1:N relationship with Asset (One employee can have multiple assigned assets)
    public List<Asset> AssignedAssets { get; set; } = [];
}
