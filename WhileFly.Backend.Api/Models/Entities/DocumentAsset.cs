using System;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Uses AssetId to additionally include information about a document that Asset refers to.
/// </summary>
public class DocumentAsset
{
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? UpdatedAt { get; set; }

}