using System;
using WhileFly.Backend.Api.Models.Enums;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Connects asset and specific entity via polymorphic key (EntityId, EntityType).
/// </summary>
public class AssetLinker
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public int EntityId { get; set; }
    public EntityType EntityType { get; set; }
    public AssetPurposeType Purpose { get; set; }
    public int SortOrder { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}