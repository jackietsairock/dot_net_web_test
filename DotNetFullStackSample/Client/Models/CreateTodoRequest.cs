using System.Text.Json.Serialization;

namespace Client.Models;

public record CreateTodoRequest([property: JsonPropertyName("title")] string Title);
