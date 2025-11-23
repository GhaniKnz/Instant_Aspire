namespace Aspire.WebApp.Clients;

public interface IGameClient
{
    Task<IReadOnlyList<GameSummary>> GetGamesAsync(
        GameFilter? filter = null,
        CancellationToken cancellationToken = default
    );

    Task<GameDetail?> GetGameDetailAsync(int id, CancellationToken cancellationToken = default);

    Task<GameDetail> CreateGameAsync(
        SaveGameRequest request,
        CancellationToken cancellationToken = default
    );

    Task<GameDetail> UpdateGameAsync(
        int id,
        SaveGameRequest request,
        CancellationToken cancellationToken = default
    );

    Task DeleteGameAsync(int id, CancellationToken cancellationToken = default);
}
