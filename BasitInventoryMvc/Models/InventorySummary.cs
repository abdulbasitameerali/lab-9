namespace BasitInventoryMvc.Models;

/// <summary>
/// Aggregate metrics displayed on the dashboard and catalog header.
/// </summary>
public class InventorySummary
{
    public int TotalProducts { get; set; }
    public int TotalUnits { get; set; }
    public int ActiveCount { get; set; }
    public int AttentionCount { get; set; }
    public decimal TotalCatalogValue { get; set; }
}
