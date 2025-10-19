using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using Client.Models;

namespace Client.Services;

public class TodoApiClient
{
    private readonly HttpClient _httpClient;

    public TodoApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyCollection<TodoItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _httpClient.GetFromJsonAsync<IReadOnlyCollection<TodoItemDto>>("api/todos", cancellationToken);
        return items ?? Array.Empty<TodoItemDto>();
    }

    public async Task<TodoItemDto?> CreateAsync(string title, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/todos", new CreateTodoRequest(title), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TodoItemDto>(cancellationToken: cancellationToken);
    }

    public async Task<TodoItemDto?> ToggleAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync($"api/todos/{id}/toggle", null, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TodoItemDto>(cancellationToken: cancellationToken);
    }
}
