using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskApi.Models;

namespace TaskApi.Tests;

public class TaskPriorityTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TaskPriorityTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateTask_WithHighPriority_ReturnsHigh()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "Urgent work", priority = "High" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.Equal("High", task!.Priority);
    }

    [Fact]
    public async Task CreateTask_WithoutPriority_DefaultsToMedium()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "Normal work" });

        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.Equal("Medium", task!.Priority);
    }

    [Fact]
    public async Task CreateTask_InvalidPriority_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "Work", priority = "Urgent" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTask_LowercasePriority_IsNormalized()
    {
        var response = await _client.PostAsJsonAsync("/tasks", new { title = "Work", priority = "low" });

        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.Equal("Low", task!.Priority);
    }

    [Fact]
    public async Task ListTasks_ShowsPriorities()
    {
        await _client.PostAsJsonAsync("/tasks", new { title = "Low task", priority = "Low" });
        await _client.PostAsJsonAsync("/tasks", new { title = "High task", priority = "High" });

        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks");

        Assert.NotNull(tasks);
        Assert.Contains(tasks!, t => t.Title == "Low task" && t.Priority == "Low");
        Assert.Contains(tasks!, t => t.Title == "High task" && t.Priority == "High");
    }

    [Fact]
    public async Task ExistingTask_WithoutPriority_IsCompatible()
    {
        var created = await (await _client.PostAsJsonAsync("/tasks", new { title = "Old task" }))
            .Content.ReadFromJsonAsync<TaskItem>();

        Assert.Equal("Medium", created!.Priority);

        var completed = await _client.PostAsync($"/tasks/{created.Id}/complete", null);

        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        var task = await completed.Content.ReadFromJsonAsync<TaskItem>();
        Assert.True(task!.IsCompleted);
        Assert.Equal("Medium", task.Priority);
    }
}
