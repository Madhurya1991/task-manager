using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.API.Services;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly string[] ValidStatuses = { "Todo", "InProgress", "Done" };

    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>Get a paginated list of tasks, optionally filtered by status.</summary>
    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { error = "page must be >= 1 and pageSize must be between 1 and 100." });

        if (status is not null && !ValidStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            return BadRequest(new { error = $"status must be one of: {string.Join(", ", ValidStatuses)}." });

        var result = await _taskService.GetTasksAsync(page, pageSize, status);
        return Ok(result);
    }

    /// <summary>Get a single task by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTask(Guid id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        return task is null ? NotFound(new { error = $"Task {id} not found." }) : Ok(task);
    }

    /// <summary>Create a new task.</summary>
    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        var created = await _taskService.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
    }

    /// <summary>Update an existing task.</summary>
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskDto dto)
    {
        var updated = await _taskService.UpdateTaskAsync(id, dto);
        return updated is null ? NotFound(new { error = $"Task {id} not found." }) : Ok(updated);
    }

    /// <summary>Delete a task.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);
        return deleted ? NoContent() : NotFound(new { error = $"Task {id} not found." });
    }
}
