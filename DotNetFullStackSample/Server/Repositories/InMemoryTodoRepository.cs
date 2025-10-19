using System.Collections.Generic;
using System.Linq;
using Server.Models;

namespace Server.Repositories;

public class InMemoryTodoRepository : ITodoRepository
{
    private readonly List<TodoItem> _items =
    [
        new TodoItem(1, "Learn ASP.NET Core", true),
        new TodoItem(2, "Build full stack sample", false)
    ];

    private int _nextId = 3;

    public IReadOnlyCollection<TodoItem> GetAll() => _items.AsReadOnly();

    public TodoItem? GetById(int id) => _items.FirstOrDefault(item => item.Id == id);

    public TodoItem Add(string title)
    {
        var item = new TodoItem(_nextId++, title, false);
        _items.Add(item);
        return item;
    }

    public TodoItem? Toggle(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return null;
        }

        var existing = _items[index];
        var toggled = existing with { IsDone = !existing.IsDone };
        _items[index] = toggled;
        return toggled;
    }
}
