using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TaskManager.Api.Extensions;

public static class UserClaimsExtensions
{
    /// <summary>Reads the logged-in user's id from the JWT.</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        return int.TryParse(value, out var id)
            ? id
            : throw new UnauthorizedAccessException("User id claim is missing.");
    }
}
