namespace TaskManager.Api.Models;

public class UserQuery
{
    public int Id { get; set; }
    public int TargetUserId { get; set; }
    public User? TargetUser { get; set; }

    public int SentByAdminId { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public string? Tag { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
