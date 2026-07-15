using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManager.API.DTOs;
using TaskManager.API.Models;
using TaskManager.API.Repositories;
using TaskManager.API.Services;
using Xunit;

namespace TaskManager.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repositoryMock;
    private readonly Mock<ILogger<TaskService>> _loggerMock;
    private readonly TaskService _sut;

    public TaskServiceTests()
    {
        _repositoryMock = new Mock<ITaskRepository>();
        _loggerMock = new Mock<ILogger<TaskService>>();
        _sut = new TaskService(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_ShouldReturnTaskDto_WithCorrectFields()
    {
        // Arrange
        var dto = new CreateTaskDto("Buy groceries", "Milk and eggs");
        var savedTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Buy groceries",
            Description = "Milk and eggs",
            Status = API.Models.TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>())).ReturnsAsync(savedTask);

        // Act
        var result = await _sut.CreateTaskAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Buy groceries");
        result.Description.Should().Be("Milk and eggs");
        result.Status.Should().Be("Todo");
        _repositoryMock.Verify(r => r.CreateAsync(It.Is<TaskItem>(t => t.Title == "Buy groceries")), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_ShouldTrimWhitespace()
    {
        // Arrange
        var dto = new CreateTaskDto("  Whitespace Title  ", null);
        var savedTask = new TaskItem { Id = Guid.NewGuid(), Title = "Whitespace Title" };
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>())).ReturnsAsync(savedTask);

        // Act
        await _sut.CreateTaskAsync(dto);

        // Assert
        _repositoryMock.Verify(r => r.CreateAsync(
            It.Is<TaskItem>(t => t.Title == "Whitespace Title")), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenNotFound_ShouldReturnNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _sut.GetTaskByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTaskAsync_WhenTaskNotFound_ShouldReturnNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _sut.UpdateTaskAsync(Guid.NewGuid(), new UpdateTaskDto(null, null, "Done"));

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTaskAsync_ShouldUpdateOnlyProvidedFields()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var existing = new TaskItem
        {
            Id = taskId,
            Title = "Original Title",
            Description = "Original Description",
            Status = API.Models.TaskStatus.Todo
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync((TaskItem t) => t);

        // Act
        var result = await _sut.UpdateTaskAsync(taskId, new UpdateTaskDto(null, null, "InProgress"));

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Original Title");     // unchanged
        result.Status.Should().Be("InProgress");         // updated
    }

    [Fact]
    public async Task UpdateTaskAsync_WithTitleAndDescription_ShouldApplyAndTrimBothFields()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var existing = new TaskItem
        {
            Id = taskId,
            Title = "Original Title",
            Description = "Original Description",
            Status = API.Models.TaskStatus.Todo
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync((TaskItem t) => t);

        // Act
        var result = await _sut.UpdateTaskAsync(taskId, new UpdateTaskDto("  Updated Title  ", "  Updated Description  ", null));

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Updated Description");
        result.Status.Should().Be("Todo"); // unchanged
    }

    [Fact]
    public async Task DeleteTaskAsync_WhenTaskExists_ShouldReturnTrue()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        // Act
        var result = await _sut.DeleteTaskAsync(Guid.NewGuid());

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetTasksAsync_ShouldReturnPagedResult()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1" },
            new() { Id = Guid.NewGuid(), Title = "Task 2" }
        };
        _repositoryMock.Setup(r => r.GetAllAsync(1, 10, null)).ReturnsAsync((tasks, 2));

        // Act
        var result = await _sut.GetTasksAsync(1, 10, status: null);

        // Assert
        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task GetTasksAsync_WithStatusFilter_ShouldPassParsedStatusToRepository()
    {
        // Arrange
        var tasks = new List<TaskItem> { new() { Id = Guid.NewGuid(), Title = "In progress task", Status = API.Models.TaskStatus.InProgress } };
        _repositoryMock.Setup(r => r.GetAllAsync(1, 10, API.Models.TaskStatus.InProgress)).ReturnsAsync((tasks, 1));

        // Act
        var result = await _sut.GetTasksAsync(1, 10, status: "InProgress");

        // Assert
        result.Items.Should().ContainSingle();
        _repositoryMock.Verify(r => r.GetAllAsync(1, 10, API.Models.TaskStatus.InProgress), Times.Once);
    }

    [Fact]
    public async Task GetTasksAsync_WithUnrecognizedStatus_ShouldTreatAsNoFilter()
    {
        // Arrange — controller validates status before calling the service, but the service
        // stays defensive: an unparseable value degrades to "no filter" rather than throwing.
        _repositoryMock.Setup(r => r.GetAllAsync(1, 10, null)).ReturnsAsync((new List<TaskItem>(), 0));

        // Act
        await _sut.GetTasksAsync(1, 10, status: "not-a-real-status");

        // Assert
        _repositoryMock.Verify(r => r.GetAllAsync(1, 10, null), Times.Once);
    }
}
