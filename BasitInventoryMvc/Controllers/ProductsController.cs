using BasitInventoryMvc.Data;
using BasitInventoryMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BasitInventoryMvc.Controllers;

public class ProductsController : Controller
{
    private readonly IInventoryRepository _repository;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IInventoryRepository repository,
        ILogger<ProductsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? status,
        string? category)
    {
        var viewModel = new ProductListViewModel
        {
            SearchTerm = search,
            SelectedStatus = status,
            SelectedCategory = category
        };

        try
        {
            viewModel.Items = await _repository.GetAllAsync(search, status, category);
            viewModel.Summary = await _repository.GetSummaryAsync();
            viewModel.Categories = await _repository.GetCategoriesAsync();
        }
        catch (SqlException ex)
        {
            _logger.LogWarning(ex, "Database query failed while loading product catalog.");
            viewModel.DatabaseError =
                "Database not ready yet. Execute sql/CreateInventoryDb.sql on (localdb)\\MSSQLLocalDB first.";
        }

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var defaults = new InventoryItem
        {
            Sku = $"BST-{Random.Shared.Next(1100, 9999)}",
            ImageUrl = "/images/products/laptop.svg",
            Status = "Active"
        };
        return View(defaults);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return View(item);
        }

        if (await _repository.SkuExistsAsync(item.Sku))
        {
            ModelState.AddModelError(nameof(item.Sku), "This SKU already exists in the catalog.");
            return View(item);
        }

        await _repository.CreateAsync(item);
        TempData["ToastSuccess"] = $"Added \"{item.Title}\" ({item.Sku.ToUpperInvariant()}) to inventory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryItem item)
    {
        if (id != item.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(item);
        }

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        if (await _repository.SkuExistsAsync(item.Sku, excludeId: id))
        {
            ModelState.AddModelError(nameof(item.Sku), "Another item already uses this SKU.");
            return View(item);
        }

        await _repository.UpdateAsync(item);
        TempData["ToastSuccess"] = $"Updated \"{item.Title}\" successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        TempData["ToastSuccess"] = $"Removed \"{item.Title}\" from inventory.";
        return RedirectToAction(nameof(Index));
    }
}
