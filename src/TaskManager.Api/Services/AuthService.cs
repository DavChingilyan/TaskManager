using Microsoft.AspNetCore.Identity;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(IUserRepository users, ITokenService tokens, IPasswordHasher<User> hasher)
    {
        _users = users;
        _tokens = tokens;
        _hasher = hasher;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var email = Normalize(request.Email);

        if (await _users.EmailExistsAsync(email))
            return null;

        var user = new User { Email = email };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        await _users.AddAsync(user);

        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponse(token, expires);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(Normalize(request.Email));
        if (user is null)
            return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return null;

        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponse(token, expires);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
