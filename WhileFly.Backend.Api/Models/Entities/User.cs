using System;
using Microsoft.AspNetCore.Identity;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// User representation class. Inherits IdentityUser.
/// </summary>
public class User : IdentityUser<int>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
