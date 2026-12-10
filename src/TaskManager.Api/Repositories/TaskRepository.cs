using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db) => _db = db;

    public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetPagedAsync(int userId, TaskQuery q)
    {
        // Every query is limited to the current user's tasks.
        IQueryable<TaskItem> query = _db.TaskItems
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        if (q.Status.HasValue)
            query = query.Where(t => t.Status == q.Status.Value);

        if (q.Priority.HasValue)
            query = query.Where(t => t.Priority == q.Priority.Value);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var text = q.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(text) ||
                (t.Description != null && t.Description.ToLower().Contains(text)));
        }

        query = (q.SortBy?.ToLowerInvariant(), q.Desc) switch
        {
            ("title", false) => query.OrderBy(t => t.Title),
            ("title", true) => query.OrderByDescending(t => t.Title),
            ("duedate", false) => query.OrderBy(t => t.DueDate),
            ("duedate", true) => query.OrderByDescending(t => t.DueDate),
            ("priority", false) => query.OrderBy(t => t.Priority),
            ("priority", true) => query.OrderByDescending(t => t.Priority),
            (_, false) => query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var total = await query.CountAsync();

        var items = await query
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<TaskItem?> GetByIdAsync(int id, int userId) =>
        _db.TaskItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task AddAsync(TaskItem task)
    {
        _db.TaskItems.Add(task);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(TaskItem task)
    {
        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
