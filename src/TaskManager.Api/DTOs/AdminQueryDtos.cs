using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

public record SendQueryRequest(
    [Required, MinLength(1)] List<int> TargetUserIds,
    [Required, StringLength(500, MinimumLength = 1)] string QueryText,
    [StringLength(100)] string? Tag = null
);

public record UserQueryResponse(
    int Id,
    int TargetUserId,
    int SentByAdminId,
    string QueryText,
    string? Tag,
    DateTime CreatedAt
);

public record UserQuerySearchRequest(
    string? Search = null,
    int? UserId = null,
    int Page = 1,
    int PageSize = 10
);