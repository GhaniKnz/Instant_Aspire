namespace Aspire.WebApp.Services;

using System.Collections.Generic;

/// <summary>
/// Provides a consistent list of platform filters shared across the catalogue and upcoming views.
/// </summary>
public static class PlatformFilterProvider
{
    public static IReadOnlyList<PlatformFilterOption> Default { get; } =
    [
        new("PC", "PC", "\uD83D\uDCBB"),
        new("PlayStation", "PlayStation", "\uD83C\uDFAE"),
        new("Xbox", "Xbox", "\uD83D\uDD79"),
        new("Nintendo", "Nintendo", "\u2728"),
    ];
}

public sealed record PlatformFilterOption(string Key, string Label, string Icon);
