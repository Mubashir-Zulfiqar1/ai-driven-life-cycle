using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskApi.Models;

namespace TaskApi.Tests;

public class TaskFilterTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TaskFilterTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FilterTasks_ByHigh_ReturnsOnlyHigh()
    {
        await _client.PostAsJsonAsync("/tasks", new { title = "High one", priority = "High" });
        await _client.PostAsJsonAsync("/tasks", new { title = "Low one", priority = "Low" });

        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks?priority=High");

        Assert.NotNull(tasks);
        Assert.Contains(tasks!, t => t.Title == "High one");
        Assert.DoesNotContain(tasks!, t => t.Title == "Low one");
        Assert.All(tasks!, t => Assert.Equal("High", t.Priority));
    }

    [Fact]
    public async Task FilterTasks_ByLow_ReturnsOnlyLow()
    {
        await _client.PostAsJsonAsync("/tasks", new { title = "Low two", priority = "Low" });
        await _client.PostAsJsonAsync("/tasks", new { title = "High two", priority = "High" });

        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks?priority=Low");

        Assert.NotNull(tasks);
        Assert.All(tasks!, t => Assert.Equal("Low", t.Priority));
    }

    [Fact]
    public async Task FilterTasks_InvalidPriority_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/tasks?priority=Urgent");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ListTasks_WithoutFilter_ReturnsAll()
    {
        await _client.PostAsJsonAsync("/tasks", new { title = "All High", priority = "High" });
        await _client.PostAsJsonAsync("/tasks", new { title = "All Low", priority = "Low" });

        var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("/tasks");

        Assert.NotNull(tasks);
        Assert.Contains(tasks!, t => t.Title == "All High");
        Assert.Contains(tasks!, t => t.Title == "All Low");
    }
}
