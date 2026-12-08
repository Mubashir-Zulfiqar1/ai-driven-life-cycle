using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskApi.Models;

namespace TaskApi.Tests;

public class TaskApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TaskApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateTask_ReturnsCreated_WithId()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "Buy milk" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(task);
        Assert.True(task!.Id > 0);
        Assert.Equal("Buy milk", task.Title);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public async Task ListTasks_ReturnsCreatedTasks()
    {
        await _client.PostAsJsonAsync("/tasks", new { title = "Task A" });
        await _client.PostAsJsonAsync("/tasks", new { title = "Task B" });

        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks");

        Assert.NotNull(tasks);
        Assert.Contains(tasks!, t => t.Title == "Task A");
        Assert.Contains(tasks!, t => t.Title == "Task B");
    }

    [Fact]
    public async Task CompleteTask_MarksCompleted()
    {
        var created = await (await _client.PostAsJsonAsync("/tasks", new { title = "Do it" }))
            .Content.ReadFromJsonAsync<TaskItem>();

        var response = await _client.PostAsync($"/tasks/{created!.Id}/complete", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.True(task!.IsCompleted);
    }

    [Fact]
    public async Task CompleteMissingTask_ReturnsNotFound()
    {
        var response = await _client.PostAsync("/tasks/9999/complete", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateTask_EmptyTitle_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
