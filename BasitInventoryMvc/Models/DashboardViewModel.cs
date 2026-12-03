namespace BasitInventoryMvc.Models;

public class DashboardViewModel
{
    public InventorySummary Summary { get; set; } = new();
    public List<InventoryItem> RecentItems { get; set; } = new();
    public string? DatabaseError { get; set; }
}
