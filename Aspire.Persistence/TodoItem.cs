namespace Aspire.Persistence;

/// <summary>
/// Represents a todo item stored in SQL Server.
/// </summary>
public class TodoItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
}