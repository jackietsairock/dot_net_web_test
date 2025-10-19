using System.Text.Json.Serialization;

namespace Client.Models;

public record TodoItemDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("isDone")] bool IsDone);
