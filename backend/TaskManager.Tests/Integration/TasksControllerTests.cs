using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using Xunit;

namespace TaskManager.Tests.Integration;

// Tests run against a real SQLite database (in-memory mode) rather than the EF InMemory
// provider — closer to production behavior (constraints, string enum conversion) and avoids
// EF Core's "multiple providers registered" error that swapping providers mid-pipeline triggers.
public class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly HttpClient _client;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
            });
        }).CreateClient();
    }

    public void Dispose() => _connection.Dispose();

    [Fact]
    public async Task POST_CreateTask_ShouldReturn201_WithCreatedTask()
    {
        var dto = new { title = "Integration Test Task", description = "Created in test" };

        var response = await _client.PostAsJsonAsync("/api/tasks", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Integration Test Task");
        body.GetProperty("status").GetString().Should().Be("Todo");
    }

    [Fact]
    public async Task GET_Tasks_ShouldReturn200_WithPagedResult()
    {
        var response = await _client.GetAsync("/api/tasks?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").ValueKind.Should().Be(JsonValueKind.Array);
        body.GetProperty("totalCount").GetInt32().Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public async Task GET_Task_WithInvalidId_ShouldReturn404()
    {
        var response = await _client.GetAsync($"/api/tasks/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GET_Tasks_WithStatusFilter_ShouldReturnOnlyMatchingTasks()
    {
        await _client.PostAsJsonAsync("/api/tasks", new { title = "Filter test task" });

        var response = await _client.GetAsync("/api/tasks?status=Todo&pageSize=100");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        foreach (var item in body.GetProperty("items").EnumerateArray())
            item.GetProperty("status").GetString().Should().Be("Todo");
    }

    [Fact]
    public async Task GET_Tasks_WithInvalidStatusFilter_ShouldReturn400()
    {
        var response = await _client.GetAsync("/api/tasks?status=NotARealStatus");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_CreateTask_WithBlankTitle_ShouldReturn400()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = "   ", description = "no title" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PATCH_UpdateTask_ShouldReturn200_WithUpdatedStatus()
    {
        // Create
        var createResp = await _client.PostAsJsonAsync("/api/tasks", new { title = "To be updated" });
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        // Update
        var updateResp = await _client.PatchAsJsonAsync($"/api/tasks/{id}", new { status = "InProgress" });

        updateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResp.Content.ReadFromJsonAsync<JsonElement>();
        updated.GetProperty("status").GetString().Should().Be("InProgress");
    }

    [Fact]
    public async Task PATCH_UpdateTask_ShouldReturn200_WithUpdatedTitleAndDescription()
    {
        // Create
        var createResp = await _client.PostAsJsonAsync("/api/tasks", new { title = "Original title", description = "Original description" });
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        // Update
        var updateResp = await _client.PatchAsJsonAsync($"/api/tasks/{id}", new { title = "Edited title", description = "Edited description" });

        updateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResp.Content.ReadFromJsonAsync<JsonElement>();
        updated.GetProperty("title").GetString().Should().Be("Edited title");
        updated.GetProperty("description").GetString().Should().Be("Edited description");
        updated.GetProperty("status").GetString().Should().Be("Todo"); // untouched by the edit
    }

    [Fact]
    public async Task DELETE_Task_ShouldReturn204()
    {
        var createResp = await _client.PostAsJsonAsync("/api/tasks", new { title = "To be deleted" });
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        var deleteResp = await _client.DeleteAsync($"/api/tasks/{id}");

        deleteResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
