using Microsoft.AspNetCore.Mvc;
using netMvcTodo.Services;

namespace netMvcTodo.Controllers;

public class TodoController : Controller
{
    private readonly TodoService _todoService;

    public TodoController(TodoService todoService)
    {
        _todoService = todoService;
    }

    public IActionResult Index(string filter = "all")
    {
        var todos = filter switch
        {
            "active" => _todoService.GetAll().Where(t => !t.IsCompleted).ToList(),
            "completed" => _todoService.GetAll().Where(t => t.IsCompleted).ToList(),
            _ => _todoService.GetAll()
        };

        ViewBag.Filter = filter;
        ViewBag.TotalCount = _todoService.GetTotalCount();
        ViewBag.ActiveCount = _todoService.GetActiveCount();
        ViewBag.CompletedCount = _todoService.GetCompletedCount();

        return View(todos);
    }

    [HttpPost]
    public IActionResult Create(string title, string filter = "all")
    {
        if (!string.IsNullOrWhiteSpace(title))
            _todoService.Add(title.Trim());

        return RedirectToAction(nameof(Index), new { filter });
    }

    [HttpPost]
    public IActionResult Toggle(int id, string filter = "all")
    {
        _todoService.Toggle(id);
        return RedirectToAction(nameof(Index), new { filter });
    }

    [HttpPost]
    public IActionResult Delete(int id, string filter = "all")
    {
        _todoService.Delete(id);
        return RedirectToAction(nameof(Index), new { filter });
    }

    [HttpPost]
    public IActionResult ClearCompleted(string filter = "all")
    {
        _todoService.ClearCompleted();
        return RedirectToAction(nameof(Index), new { filter });
    }
}
