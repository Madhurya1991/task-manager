namespace TaskManager.API.DTOs;

public record CreateTaskDto(
    string Title,
    string? Description
);
