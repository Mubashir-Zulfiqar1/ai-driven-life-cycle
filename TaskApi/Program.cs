using TaskApi.Models;
using TaskApi.Services;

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

app.MapGet("/tasks", (TaskStore store) => Results.Ok(store.GetAll()));

app.MapGet("/tasks/{id:int}", (int id, TaskStore store) =>
    store.GetById(id) is TaskItem task ? Results.Ok(task) : Results.NotFound());

app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Title is required." });
    }
    var task = store.Add(request.Title.Trim());
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPost("/tasks/{id:int}/complete", (int id, TaskStore store) =>
    store.Complete(id) is TaskItem task ? Results.Ok(task) : Results.NotFound());

app.Run();

public partial class Program { }

public record CreateTaskRequest(string Title);
