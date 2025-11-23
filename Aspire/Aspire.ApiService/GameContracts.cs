namespace Aspire.ApiService;

using Aspire.Persistence;

public sealed record GameSummaryDto(
    int Id,
    string Title,
    string Subtitle,
    string Platform,
    string Genre,
    string Publisher,
    DateOnly? ReleaseDate,
    decimal? Price,
    string DescriptionShort,
    string CoverUrl,
    string ThumbnailUrl,
    string Tags,
    string? GalleryUrls,
    string? Editions,
    string? FeatureList
);

public sealed record GameDetailDto(
    int Id,
    string Title,
    string Subtitle,
    string Platform,
    string Genre,
    string Publisher,
    DateOnly? ReleaseDate,
    decimal? Price,
    string ThumbnailUrl,
    string CoverUrl,
    string DescriptionShort,
    string? DescriptionLong,
    string Tags,
    string? GalleryUrls,
    string? Editions,
    string? FeatureList
);

public sealed record GameQueryParameters(
    string? Platform,
    string? Genre,
    string? Publisher,
    DateOnly? MinReleaseDate,
    DateOnly? MaxReleaseDate,
    decimal? MinPrice,
    decimal? MaxPrice,
    string? Search,
    string? Tags
);

public abstract record GameRequestBase
{
    public string Title { get; init; } = string.Empty;

    public string Subtitle { get; init; } = string.Empty;

    public string Platform { get; init; } = string.Empty;

    public string Genre { get; init; } = string.Empty;

    public string Publisher { get; init; } = string.Empty;

    public DateOnly? ReleaseDate { get; init; }

    public decimal? Price { get; init; }

    public string ThumbnailUrl { get; init; } = string.Empty;

    public string CoverUrl { get; init; } = string.Empty;

    public string DescriptionShort { get; init; } = string.Empty;

    public string? DescriptionLong { get; init; }

    public string Tags { get; init; } = string.Empty;

    public string? GalleryUrls { get; init; }

    public string? Editions { get; init; }

    public string? FeatureList { get; init; }
}

public sealed record CreateGameRequest : GameRequestBase;

public sealed record UpdateGameRequest : GameRequestBase;

internal static class GameValidation
{
    private const int TitleMaxLength = 200;
    private const int SubtitleMaxLength = 200;
    private const int TextMaxLength = 500;
    private const int UrlMaxLength = 500;
    private const int LongDescriptionMaxLength = 4000;

    public static IDictionary<string, string[]> Validate(GameRequestBase request)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        ValidateRequiredText(request.Title, nameof(Game.Title), TitleMaxLength, errors);
        ValidateRequiredText(request.Subtitle, nameof(Game.Subtitle), SubtitleMaxLength, errors);
        ValidateRequiredText(request.Platform, nameof(Game.Platform), 100, errors);
        ValidateRequiredText(request.Genre, nameof(Game.Genre), 120, errors);
        ValidateRequiredText(request.Publisher, nameof(Game.Publisher), 120, errors);
        ValidateRequiredText(request.DescriptionShort, nameof(Game.DescriptionShort), TextMaxLength, errors);
        ValidateOptionalText(request.DescriptionLong, nameof(Game.DescriptionLong), LongDescriptionMaxLength, errors);
        ValidateRequiredText(request.ThumbnailUrl, nameof(Game.ThumbnailUrl), UrlMaxLength, errors);
        ValidateRequiredText(request.CoverUrl, nameof(Game.CoverUrl), UrlMaxLength, errors);
        ValidateOptionalText(request.Tags, nameof(Game.Tags), 300, errors);
        ValidateOptionalText(request.GalleryUrls, nameof(Game.GalleryUrls), 1500, errors);
        ValidateUrl(request.ThumbnailUrl, nameof(Game.ThumbnailUrl), errors);
        ValidateUrl(request.CoverUrl, nameof(Game.CoverUrl), errors);

        return errors.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase
        );
    }

    private static void ValidateRequiredText(
        string? value,
        string fieldName,
        int maxLength,
        IDictionary<string, List<string>> errors
    )
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            AddError(errors, fieldName, $"{fieldName} is required.");
            return;
        }

        if (value.Length > maxLength)
        {
            AddError(errors, fieldName, $"{fieldName} cannot exceed {maxLength} characters.");
        }
    }

    private static void ValidateOptionalText(
        string? value,
        string fieldName,
        int maxLength,
        IDictionary<string, List<string>> errors
    )
    {
        if (!string.IsNullOrWhiteSpace(value) && value.Length > maxLength)
        {
            AddError(errors, fieldName, $"{fieldName} cannot exceed {maxLength} characters.");
        }
    }

    private static void ValidateUrl(
        string? value,
        string fieldName,
        IDictionary<string, List<string>> errors
    )
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        var trimmed = value.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        {
            AddError(errors, fieldName, $"{fieldName} must be a valid HTTP or HTTPS url.");
        }
    }

    private static void AddError(
        IDictionary<string, List<string>> errors,
        string fieldName,
        string message
    )
    {
        if (!errors.TryGetValue(fieldName, out var messages))
        {
            messages = [];
            errors[fieldName] = messages;
        }

        messages.Add(message);
    }
}

internal static class GameMappingExtensions
{
    public static GameSummaryDto ToSummaryDto(this Game entity) =>
        new(
            entity.Id,
            entity.Title,
            entity.Subtitle,
            entity.Platform,
            entity.Genre,
            entity.Publisher,
            entity.ReleaseDate,
            entity.Price,
            entity.DescriptionShort,
            entity.CoverUrl,
            entity.ThumbnailUrl,
            entity.Tags,
            entity.GalleryUrls,
            entity.Editions,
            entity.FeatureList
        );

    public static GameDetailDto ToDetailDto(this Game entity) =>
        new(
            entity.Id,
            entity.Title,
            entity.Subtitle,
            entity.Platform,
            entity.Genre,
            entity.Publisher,
            entity.ReleaseDate,
            entity.Price,
            entity.ThumbnailUrl,
            entity.CoverUrl,
            entity.DescriptionShort,
            entity.DescriptionLong,
            entity.Tags,
            entity.GalleryUrls,
            entity.Editions,
            entity.FeatureList
        );

    public static Game Apply(this Game entity, GameRequestBase request)
    {
        entity.Title = request.Title?.Trim() ?? string.Empty;
        entity.Subtitle = request.Subtitle?.Trim() ?? string.Empty;
        entity.Platform = request.Platform?.Trim() ?? string.Empty;
        entity.Genre = request.Genre?.Trim() ?? string.Empty;
        entity.Publisher = request.Publisher?.Trim() ?? string.Empty;
        entity.ReleaseDate = request.ReleaseDate;
        entity.Price = request.Price;
        entity.ThumbnailUrl = request.ThumbnailUrl?.Trim() ?? string.Empty;
        entity.CoverUrl = request.CoverUrl?.Trim() ?? string.Empty;
        entity.GalleryUrls = string.IsNullOrWhiteSpace(request.GalleryUrls)
            ? null
            : request.GalleryUrls.Trim();
        entity.DescriptionShort = request.DescriptionShort?.Trim() ?? string.Empty;
        entity.DescriptionLong = string.IsNullOrWhiteSpace(request.DescriptionLong)
            ? null
            : request.DescriptionLong.Trim();
        entity.Tags = request.Tags?.Trim() ?? string.Empty;
        entity.Editions = string.IsNullOrWhiteSpace(request.Editions) ? null : request.Editions.Trim();
        entity.FeatureList = string.IsNullOrWhiteSpace(request.FeatureList) ? null : request.FeatureList.Trim();

        return entity;
    }
}
