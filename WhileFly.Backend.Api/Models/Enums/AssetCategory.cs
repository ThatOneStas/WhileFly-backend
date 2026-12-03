namespace WhileFly.Backend.Api.Models.Enums;

/// <summary>
/// Represents the type of file the asset is pointing to.
/// </summary>
public enum AssetCategory
{
    /// <summary>
    /// General type, includes any other file that does not fit any other representation type.
    /// </summary>
    File = 0,
    Image = 1,
    Video = 2,
    Audio = 3,
    Document = 4,
    Archive = 5 
}
