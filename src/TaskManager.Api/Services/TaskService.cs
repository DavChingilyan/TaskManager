using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;

    public TaskService(ITaskRepository tasks) => _tasks = tasks;

    public async Task<PagedResult<TaskResponse>> GetAsync(int userId, TaskQuery query)
    {
        var (items, total) = await _tasks.GetPagedAsync(userId, query);
        var responses = items.Select(ToResponse).ToList();
        return new PagedResult<TaskResponse>(responses, query.Page, query.PageSize, total);
    }

    public async Task<TaskResponse?> GetByIdAsync(int userId, int id)
    {
        var task = await _tasks.GetByIdAsync(id, userId);
        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = userId
        };

        await _tasks.AddAsync(task);
        return ToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(int userId, int id, UpdateTaskRequest request)
    {
        var task = await _tasks.GetByIdAsync(id, userId);
        if (task is null)
            return null;

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;

        await _tasks.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var task = await _tasks.GetByIdAsync(id, userId);
        if (task is null)
            return false;

        await _tasks.DeleteAsync(task);
        return true;
    }

    private static TaskResponse ToResponse(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Priority, t.Status, t.DueDate, t.CreatedAt);
}
