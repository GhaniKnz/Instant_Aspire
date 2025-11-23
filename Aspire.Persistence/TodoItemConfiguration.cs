namespace Aspire.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Isolates the EF Core configuration for <see cref="TodoItem" />.
/// </summary>
public sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.ToTable("T_TodoItems");
        builder.HasKey(todo => todo.Id);
        builder.Property(todo => todo.Title).IsRequired().HasMaxLength(200);
    }
}
