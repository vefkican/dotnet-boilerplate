using boilerplate.Core.Common;

namespace boilerplate.Core.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;

    // Foreign key
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}