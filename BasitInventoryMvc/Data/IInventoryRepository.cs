using BasitInventoryMvc.Models;

namespace BasitInventoryMvc.Data;

/// <summary>
/// Defines CRUD and reporting operations for inventory products.
/// </summary>
public interface IInventoryRepository
{
    Task<List<InventoryItem>> GetAllAsync(
        string? searchTerm = null,
        string? status = null,
        string? category = null);

    Task<List<InventoryItem>> GetRecentAsync(int count = 4);
    Task<List<string>> GetCategoriesAsync();
    Task<InventorySummary> GetSummaryAsync();
    Task<InventoryItem?> GetByIdAsync(int id);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null);
    Task<int> CreateAsync(InventoryItem item);
    Task<bool> UpdateAsync(InventoryItem item);
    Task<bool> DeleteAsync(int id);
}
