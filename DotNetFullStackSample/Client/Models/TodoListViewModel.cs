using System.Collections.Generic;

namespace Client.Models;

public class TodoListViewModel
{
    public required IReadOnlyCollection<TodoItemDto> Items { get; init; }

    public string? ErrorMessage { get; init; }
}
