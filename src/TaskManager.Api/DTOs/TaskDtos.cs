using System.ComponentModel.DataAnnotations;
using TaskManager.Api.Models;

namespace TaskManager.Api.DTOs;

public class CreateTaskRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }
}

public class UpdateTaskRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public TaskState Status { get; set; } = TaskState.Todo;

    public DateTime? DueDate { get; set; }
}

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskState Status,
    DateTime? DueDate,
    DateTime CreatedAt);

public class TaskQuery
{
    public TaskState? Status { get; set; }
    public TaskPriority? Priority { get; set; }

    /// <summary>Search text in title or description.</summary>
    public string? Search { get; set; }

    /// <summary>createdAt (default), title, dueDate or priority.</summary>
    public string SortBy { get; set; } = "createdAt";

    public bool Desc { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 10;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
