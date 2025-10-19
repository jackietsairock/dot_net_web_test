using Client.Models;
using Client.Services;
using Microsoft.AspNetCore.Mvc;

namespace Client.Controllers;

public class HomeController : Controller
{
    private readonly TodoApiClient _apiClient;

    public HomeController(TodoApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _apiClient.GetAllAsync();
        var viewModel = new TodoListViewModel
        {
            Items = items,
            ErrorMessage = TempData["ErrorMessage"] as string
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["ErrorMessage"] = "Please enter a task before adding it.";
            return RedirectToAction(nameof(Index));
        }

        var created = await _apiClient.CreateAsync(title);
        if (created is null)
        {
            TempData["ErrorMessage"] = "Unable to create the todo item. Is the API running?";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var updated = await _apiClient.ToggleAsync(id);
        if (updated is null)
        {
            TempData["ErrorMessage"] = "Unable to update the todo item.";
        }

        return RedirectToAction(nameof(Index));
    }
}
