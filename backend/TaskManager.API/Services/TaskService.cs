using TaskManager.API.DTOs;
using TaskManager.API.Models;
using TaskManager.API.Repositories;

namespace TaskManager.API.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PagedResult<TaskDto>> GetTasksAsync(int page, int pageSize, string? status)
    {
        Models.TaskStatus? parsedStatus = null;
        if (status is not null && Enum.TryParse<Models.TaskStatus>(status, true, out var s))
            parsedStatus = s;

        var (items, total) = await _repository.GetAllAsync(page, pageSize, parsedStatus);
        var dtos = items.Select(MapToDto);
        return new PagedResult<TaskDto>(dtos, total, page, pageSize);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(Guid id)
    {
        var task = await _repository.GetByIdAsync(id);
        return task is null ? null : MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim()
        };

        var created = await _repository.CreateAsync(task);
        _logger.LogInformation("Created task {TaskId} with title '{Title}'", created.Id, created.Title);
        return MapToDto(created);
    }

    public async Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("Attempted to update non-existent task {TaskId}", id);
            return null;
        }

        // Only update fields that were provided
        if (dto.Title is not null) existing.Title = dto.Title.Trim();
        if (dto.Description is not null) existing.Description = dto.Description.Trim();
        if (dto.Status is not null && Enum.TryParse<Models.TaskStatus>(dto.Status, true, out var status))
            existing.Status = status;

        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(existing);
        _logger.LogInformation("Updated task {TaskId}", id);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (deleted) _logger.LogInformation("Deleted task {TaskId}", id);
        else _logger.LogWarning("Attempted to delete non-existent task {TaskId}", id);
        return deleted;
    }

    private static TaskDto MapToDto(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status.ToString(),
        task.CreatedAt,
        task.UpdatedAt
    );
}
