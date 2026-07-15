namespace TaskManager.API.DTOs;

public record UpdateTaskDto(
    string? Title,
    string? Description,
    string? Status
);
