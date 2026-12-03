namespace BasitInventoryMvc.Models;

public class ProductListViewModel
{
    public List<InventoryItem> Items { get; set; } = new();
    public InventorySummary Summary { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? SearchTerm { get; set; }
    public string? SelectedStatus { get; set; }
    public string? SelectedCategory { get; set; }
    public string? DatabaseError { get; set; }
}
