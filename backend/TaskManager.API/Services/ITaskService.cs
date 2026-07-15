using TaskManager.API.DTOs;

namespace TaskManager.API.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetTasksAsync(int page, int pageSize, string? status);
    Task<TaskDto?> GetTaskByIdAsync(Guid id);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
    Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto);
    Task<bool> DeleteTaskAsync(Guid id);
}
