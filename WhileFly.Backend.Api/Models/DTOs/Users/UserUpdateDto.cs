using System;

namespace WhileFly.Backend.Api.Models.DTOs.Users;

public class UserUpdateDto
{
    public int Id { get; set; }
    public string? UserName { get; set; }
}
