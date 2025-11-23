namespace Aspire.WebApp.Clients;

using System.Net;
using System.Net.Http.Json;

public sealed class GameClient(HttpClient httpClient) : IGameClient
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IReadOnlyList<GameSummary>> GetGamesAsync(
        GameFilter? filter = null,
        CancellationToken cancellationToken = default
    )
    {
        var uri = BuildListUri(filter);
        var response = await _httpClient.GetAsync(uri, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return Array.Empty<GameSummary>();
        }

        response.EnsureSuccessStatusCode();

        var payload =
            await response.Content.ReadFromJsonAsync<List<GameSummary>>(cancellationToken: cancellationToken);

        return payload ?? [];
    }

    public async Task<GameDetail?> GetGameDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/games/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GameDetail>(cancellationToken: cancellationToken);
    }

    public async Task<GameDetail> CreateGameAsync(
        SaveGameRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var response = await _httpClient.PostAsJsonAsync("/api/games", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GameDetail>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The API did not return the created game payload.");
    }

    public async Task<GameDetail> UpdateGameAsync(
        int id,
        SaveGameRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/games/{id}", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GameDetail>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The API did not return the updated game payload.");
    }

    public async Task DeleteGameAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"/api/games/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return;
        }

        response.EnsureSuccessStatusCode();
    }

    private static string BuildListUri(GameFilter? filter)
    {
        if (filter is null)
        {
            return "/api/games";
        }

        var parameters = new List<string>();

        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                parameters.Add($"{key}={Uri.EscapeDataString(value)}");
            }
        }

        Add("search", filter.Search);
        Add("platform", filter.Platform);
        Add("genre", filter.Genre);
        Add("publisher", filter.Publisher);
        Add("tags", filter.Tags);

        if (filter.MinReleaseDate is { } minDate)
        {
            parameters.Add($"minReleaseDate={minDate:yyyy-MM-dd}");
        }

        if (filter.MaxReleaseDate is { } maxDate)
        {
            parameters.Add($"maxReleaseDate={maxDate:yyyy-MM-dd}");
        }

        if (filter.MinPrice is { } minPrice)
        {
            parameters.Add($"minPrice={minPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        }

        if (filter.MaxPrice is { } maxPrice)
        {
            parameters.Add($"maxPrice={maxPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        }

        var qs = string.Join("&", parameters);
        return string.IsNullOrEmpty(qs) ? "/api/games" : $"/api/games?{qs}";
    }
}
