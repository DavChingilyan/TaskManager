using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

public interface ITaskService
{
    Task<PagedResult<TaskResponse>> GetAsync(int userId, TaskQuery query);
    Task<TaskResponse?> GetByIdAsync(int userId, int id);
    Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(int userId, int id, UpdateTaskRequest request);
    Task<bool> DeleteAsync(int userId, int id);
}
