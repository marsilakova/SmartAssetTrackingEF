namespace SmartAssetTrackingEF.Models;

public class Office
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public string CurrencySymbol { get; set; } = "$";
    public decimal ExchangeRateToUsd { get; set; } = 1.0m;

    // 1:N relationship (One office has many employees)
    public List<Employee> Employees { get; set; } = [];
}
