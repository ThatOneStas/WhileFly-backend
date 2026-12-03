using System;
using WhileFly.Backend.Api.Models.Enums;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Represents a class of an email verification session containing hash of verification code,
/// origin of which is sent to user's email for verification. Additionaly contains number of
/// failed attempts. 
/// </summary>
public class EmailVerificationSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Email { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public EmailVerificationPurpose Purpose { get; set; }
    public int Attempts { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}
