using TaskApi.Models;
using TaskApi.Services;

static string? NormalizePriority(string? priority)
{
    if (string.IsNullOrWhiteSpace(priority))
    {
        return "Medium";
    }
    return priority.Trim().ToLowerInvariant() switch
    {
        "low" => "Low",
        "medium" => "Medium",
        "high" => "High",
        _ => null
    };
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TaskStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/tasks", (string? priority, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(priority))
    {
        return Results.Ok(store.GetAll());
    }
    var normalized = NormalizePriority(priority);
    if (normalized is null)
    {
        return Results.BadRequest(new { error = "Priority must be Low, Medium or High." });
    }
    return Results.Ok(store.GetAll().Where(t => t.Priority == normalized).ToList());
});

app.MapGet("/tasks/{id:int}", (int id, TaskStore store) =>
    store.GetById(id) is TaskItem task ? Results.Ok(task) : Results.NotFound());

app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Title is required." });
    }
    var priority = NormalizePriority(request.Priority);
    if (priority is null)
    {
        return Results.BadRequest(new { error = "Priority must be Low, Medium or High." });
    }
    var task = store.Add(request.Title.Trim(), priority);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPost("/tasks/{id:int}/complete", (int id, TaskStore store) =>
    store.Complete(id) is TaskItem task ? Results.Ok(task) : Results.NotFound());

app.Run();

public partial class Program { }

public record CreateTaskRequest(string Title, string? Priority = null);
