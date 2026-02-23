using netMvcTodo.Models;

namespace netMvcTodo.Services;

public class TodoService
{
    private static readonly List<TodoItem> _todos = new();
    private static int _nextId = 1;

    public List<TodoItem> GetAll() =>
        _todos.OrderByDescending(t => t.CreatedAt).ToList();

    public int GetTotalCount() => _todos.Count;
    public int GetCompletedCount() => _todos.Count(t => t.IsCompleted);
    public int GetActiveCount() => _todos.Count(t => !t.IsCompleted);

    public void Add(string title)
    {
        _todos.Add(new TodoItem
        {
            Id = _nextId++,
            Title = title,
            IsCompleted = false,
            CreatedAt = DateTime.Now
        });
    }

    public void Toggle(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo != null)
            todo.IsCompleted = !todo.IsCompleted;
    }

    public void Delete(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo != null)
            _todos.Remove(todo);
    }

    public void ClearCompleted()
    {
        _todos.RemoveAll(t => t.IsCompleted);
    }
}
