using System;
using WhileFly.Backend.Api.Models.Enums;

namespace WhileFly.Backend.Api.Models.Entities;

/// <summary>
/// Asset saves the path to an object contained in the asset storage.
/// Includes addtional information about the pointed asset.
/// </summary>
public class Asset
{
    public int Id { get; set; }
    public int? UploadedByUserId { get; set; }
    public User? UploadedByUser { get; set; }
    public int? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    public string BucketName { get; set; } = string.Empty;
    public string ObjectName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public AssetCategory Category { get; set; }
    public long SizeBytes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
