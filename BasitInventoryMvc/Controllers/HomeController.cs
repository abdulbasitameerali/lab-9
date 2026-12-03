using System.Diagnostics;
using BasitInventoryMvc.Data;
using BasitInventoryMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BasitInventoryMvc.Controllers;

public class HomeController : Controller
{
    private readonly IInventoryRepository _repository;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IInventoryRepository repository,
        ILogger<HomeController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel();

        try
        {
            model.Summary = await _repository.GetSummaryAsync();
            model.RecentItems = await _repository.GetRecentAsync(4);
        }
        catch (SqlException ex)
        {
            _logger.LogWarning(ex, "Database query failed while loading dashboard.");
            model.DatabaseError =
                "Unable to connect to BasitInventoryDb. Run sql/CreateInventoryDb.sql in SQL Server LocalDB and refresh.";
        }

        return View(model);
    }

    public IActionResult LabInfo()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
