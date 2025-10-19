using Server.Models;

namespace Server.Repositories;

public interface ITodoRepository
{
    IReadOnlyCollection<TodoItem> GetAll();
    TodoItem? GetById(int id);
    TodoItem Add(string title);
    TodoItem? Toggle(int id);
}
