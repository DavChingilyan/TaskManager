using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

public interface IUserQueryRepository
{
    Task AddRangeAsync(IEnumerable<UserQuery> queries);
    Task<(IReadOnlyList<UserQuery> Items, int TotalCount)> SearchAsync(UserQuerySearchRequest request);
    Task<IReadOnlyList<UserQuery>> GetForUserAsync(int userId);
}

public class UserQueryRepository : IUserQueryRepository
{
    private readonly AppDbContext _db;

    public UserQueryRepository(AppDbContext db) => _db = db;

    public async Task AddRangeAsync(IEnumerable<UserQuery> queries)
    {
        await _db.UserQueries.AddRangeAsync(queries);
        await _db.SaveChangesAsync();
    }

    public async Task<(IReadOnlyList<UserQuery> Items, int TotalCount)> SearchAsync(UserQuerySearchRequest r)
    {
        IQueryable<UserQuery> q = _db.UserQueries.AsNoTracking();

        if (r.UserId.HasValue)
            q = q.Where(x => x.TargetUserId == r.UserId.Value);

        if (!string.IsNullOrWhiteSpace(r.Search))
        {
            var term = r.Search.Trim().ToLower();
            q = q.Where(x =>
                x.QueryText.ToLower().Contains(term) ||
                (x.Tag != null && x.Tag.ToLower().Contains(term)));
        }

        var page = r.Page < 1 ? 1 : r.Page;
        var pageSize = r.PageSize is < 1 or > 100 ? 10 : r.PageSize;

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<IReadOnlyList<UserQuery>> GetForUserAsync(int userId) =>
        await _db.UserQueries
            .AsNoTracking()
            .Where(x => x.TargetUserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
}