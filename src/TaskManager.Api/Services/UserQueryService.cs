using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace TaskManager.Api.Services;

public interface IUserQueryService
{
    Task<IReadOnlyList<UserQueryResponse>> SendAsync(int adminId, SendQueryRequest request);
    Task<PagedResult<UserQueryResponse>> SearchAsync(UserQuerySearchRequest request);
    Task<IReadOnlyList<UserQueryResponse>> GetMyQueriesAsync(int userId);
}

public class UserQueryService : IUserQueryService
{
    private readonly IUserQueryRepository _repo;
    private readonly AppDbContext _db;

    public UserQueryService(IUserQueryRepository repo, AppDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<IReadOnlyList<UserQueryResponse>> SendAsync(int adminId, SendQueryRequest request)
    {
        var distinctIds = request.TargetUserIds.Distinct().ToList();
        var existingIds = await _db.Users
            .AsNoTracking()
            .Where(u => distinctIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToListAsync();

        var records = existingIds.Select(targetId => new UserQuery
        {
            TargetUserId = targetId,
            SentByAdminId = adminId,
            QueryText = request.QueryText.Trim(),
            Tag = request.Tag?.Trim()
        }).ToList();

        await _repo.AddRangeAsync(records);
        return records.Select(ToResponse).ToList();
    }

    public async Task<PagedResult<UserQueryResponse>> SearchAsync(UserQuerySearchRequest request)
    {
        var (items, total) = await _repo.SearchAsync(request);
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 10 : request.PageSize;
        return new PagedResult<UserQueryResponse>(items.Select(ToResponse).ToList(), page, pageSize, total);
    }

    public async Task<IReadOnlyList<UserQueryResponse>> GetMyQueriesAsync(int userId)
    {
        var items = await _repo.GetForUserAsync(userId);
        return items.Select(ToResponse).ToList();
    }

    private static UserQueryResponse ToResponse(UserQuery q) =>
        new(q.Id, q.TargetUserId, q.SentByAdminId, q.QueryText, q.Tag, q.CreatedAt);
}