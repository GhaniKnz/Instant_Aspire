using System.Net.Http.Headers;
using System.Net.Http.Json;
using Aspire.TestProject.Data;
using Aspire.TestProject.Helpers;
using Aspire.TestProject.Models;

namespace Aspire.TestProject.Tests;

[ClassDataSource<HttpClientDataClass>]
public class ApiTests(HttpClientDataClass httpClientData)
{
    private readonly HttpClient httpClient = httpClientData.HttpClient;

    [Test]
    public async Task GetTodos_ReturnsUnauthorized_WhenMissingToken()
    {
        var response = await httpClient.GetAsync("/api/todo");
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.Unauthorized);
    }

    [Test]
    public async Task GetTodos_ReturnsSeededItems_ForGestionnaire()
    {
        var token = await KeycloakTokenHelper.GetUserTokenAsync("gestionnaire", "gestionnaire");
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/todo");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var todos = await response.Content.ReadFromJsonAsync<List<TodoItem>>();
        await Assert.That(todos).IsNotNull();
        await Assert.That(todos!.Count).IsGreaterThan(0);
    }

    [Test]
    public async Task PostTodo_RequiresGestionnaireRole()
    {
        var lecteurToken = await KeycloakTokenHelper.GetUserTokenAsync("lecteur", "lecteur");
        var lecteurResponse = await SendTodoCreationAsync(lecteurToken, "Tâche refusée");
        await Assert.That(lecteurResponse.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

        var gestionnaireToken = await KeycloakTokenHelper.GetUserTokenAsync("gestionnaire", "gestionnaire");
        var gestionnaireResponse = await SendTodoCreationAsync(gestionnaireToken, "Tâche validée");
        await Assert.That(gestionnaireResponse.StatusCode).IsEqualTo(HttpStatusCode.Created);
    }

    private async Task<HttpResponseMessage> SendTodoCreationAsync(string accessToken, string title)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/todo");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { Title = title });

        return await httpClient.SendAsync(request);
    }
}