using Microsoft.Extensions.Configuration;
using Server.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    var clientOrigin = builder.Configuration.GetValue<string>("ClientOrigin") ?? "http://localhost:5010";
    options.AddPolicy("AllowFrontEnd", policy =>
    {
        policy
            .WithOrigins(clientOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontEnd");
app.MapControllers();

app.Run();

public partial class Program
{
    // Exposed for integration testing
}
