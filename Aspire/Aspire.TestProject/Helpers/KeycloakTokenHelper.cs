namespace Aspire.TestProject.Helpers;

using System.Net.Http.Json;
using System.Text.Json.Serialization;

internal static class KeycloakTokenHelper
{
    private const string TokenEndpoint = "/realms/myapp/protocol/openid-connect/token";
    private const string ClientId = "front";
    private const string Scope = "openid profile email api";

    public static async Task<string> GetUserTokenAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        if (GlobalSetup.App is null)
        {
            throw new InvalidOperationException("Distributed app host not initialized.");
        }

        using var httpClient = GlobalSetup.App.CreateHttpClient("keycloak");

        var payload = new Dictionary<string, string?>
        {
            ["grant_type"] = "password",
            ["client_id"] = ClientId,
            ["username"] = username,
            ["password"] = password,
            ["scope"] = Scope,
        };

        using var response = await httpClient.PostAsync(TokenEndpoint, new FormUrlEncodedContent(payload), cancellationToken);
        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
        return tokenResponse?.AccessToken ?? throw new InvalidOperationException("Failed to resolve access_token from Keycloak response.");
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}
