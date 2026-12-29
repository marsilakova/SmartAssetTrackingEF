namespace SmartAssetTrackingEF.Models;

public class AccessBadge
{
    public int Id { get; set; }
    public string BadgeNumber { get; set; } = string.Empty;
    public string AccessZone { get; set; } = "Standard";
    public DateTime IssuedDate { get; set; }
    public bool IsActive { get; set; } = true;

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
