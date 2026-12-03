using System;
using WhileFly.Backend.Api.Models.Enums;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Is connected with original ImageAsset and serves for optimizing the work
/// with images by giving an opportunity to send lower quality
/// images instead of sending the original ones.
/// </summary>
public class ImageAssetVariant
{
    public int Id { get; set; }
    public int ImageAssetId { get; set; }
    public ImageAsset ImageAsset { get; set; } = null!;
    public string ObjectName { get; set; } = string.Empty;
    public ImageAssetVariantSizeType SizeType { get; set; }
    public ImageAssetFormatType FormatType { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public long SizeBytes { get; set; }
}