using TaskManager.API.Models;

namespace TaskManager.API.Data;

// Populates a handful of sample tasks on first run so the app isn't empty out of the box.
// Runs once — skipped if the Tasks table already has rows.
public static class SeedData
{
    public static void EnsureSeeded(AppDbContext db)
    {
        if (db.Tasks.Any()) return;

        var now = DateTime.UtcNow;
        db.Tasks.AddRange(
            new TaskItem { Title = "Set up project repository", Description = "Initialize the backend and frontend projects.", Status = Models.TaskStatus.Done, CreatedAt = now.AddDays(-3), UpdatedAt = now.AddDays(-3) },
            new TaskItem { Title = "Design task data model", Description = "Define fields, status values, and validation rules.", Status = Models.TaskStatus.Done, CreatedAt = now.AddDays(-2), UpdatedAt = now.AddDays(-1) },
            new TaskItem { Title = "Build task list API", Description = "Implement CRUD endpoints with pagination and filtering.", Status = Models.TaskStatus.InProgress, CreatedAt = now.AddDays(-1), UpdatedAt = now },
            new TaskItem { Title = "Wire up frontend to API", Description = "Connect the React UI to the backend endpoints.", Status = Models.TaskStatus.Todo, CreatedAt = now },
            new TaskItem { Title = "Write README", Description = null, Status = Models.TaskStatus.Todo, CreatedAt = now }
        );

        db.SaveChanges();
    }
}
