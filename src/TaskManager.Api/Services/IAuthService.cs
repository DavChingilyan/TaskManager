using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

public interface IAuthService
{
    /// <summary>Returns null if the email is already registered.</summary>
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);

    /// <summary>Returns null if the email or password is wrong.</summary>
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
