namespace Aspire.Persistence;

/// <summary>
/// Represents a video game entry for the gaming catalog.
/// </summary>
public class Game
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Subtitle { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public string Genre { get; set; } = string.Empty;

    public string Publisher { get; set; } = string.Empty;

    public DateOnly? ReleaseDate { get; set; }

    public decimal? Price { get; set; }

    public string ThumbnailUrl { get; set; } = string.Empty;

    public string CoverUrl { get; set; } = string.Empty;

    public string? GalleryUrls { get; set; }

    public string? Editions { get; set; }

    public string? FeatureList { get; set; }

    public string DescriptionShort { get; set; } = string.Empty;

    public string? DescriptionLong { get; set; }

    public string Tags { get; set; } = string.Empty;
}
