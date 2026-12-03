using System;

namespace WhileFly.Backend.Api.Models.DTOs.Users;

public class UserDto
{
    public int Id { get; set; }
    public string? UserName { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public string? Avatar { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
