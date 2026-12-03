using System;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Uses AssetId to additionally include information about an image that Asset refers to.
/// </summary>
public class ImageAsset
{
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public string? Title { get; set; }
    public string? Alt { get; set; }
    public int Width { get; set;}
    public int Height { get; set;}
    public DateTime? UpdatedAt { get; set; }
    public ICollection<ImageAssetVariant> Variants { get; set; } = [];
}
