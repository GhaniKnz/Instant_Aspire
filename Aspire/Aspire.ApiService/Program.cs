using System.Linq;
using Aspire.ApiService;
using Aspire.Microsoft.EntityFrameworkCore.SqlServer;
using Aspire.Persistence;
using Aspire.ServiceDefaults;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

builder.AddSqlServerDbContext<MyAppContext>("MyAppDb");

// Add services to the container.
builder.Services.AddProblemDetails();
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
        {
            options.Authority = builder.Configuration["Authentication:OIDC:Authority"];
            options.Audience = builder.Configuration["Authentication:OIDC:Audience"];
            options.RequireHttpsMetadata = false; // in local, we work in http
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                NameClaimType = "name", // map "name" claim to ClaimsPrincipal.Name
                RoleClaimType = "role", // map "role" claim to ClaimsPrincipal.Role
            };
            options.MapInboundClaims = false; // to keep original claim types
        }
    );
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

app.MapEndpoints();

if (app.Environment.IsDevelopment())
{
    // Ensure database is created/migrated and seeded using the configured execution strategy (retries, resiliency, etc.)
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<MyAppContext>();
    var executionStrategy = context.Database.CreateExecutionStrategy();

    await executionStrategy.ExecuteAsync(async () =>
    {
        var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
        if (!appliedMigrations.Any())
        {
            // Database was created previously without migrations (EnsureCreated). Drop it to let migrations take over.
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.MigrateAsync();

        if (!await context.Games.AnyAsync())
        {
            context.Games.AddRange(GetSeedGames());
            await context.SaveChangesAsync();
        }
    });
}

app.Run();

static IEnumerable<Game> GetSeedGames() => Array.Empty<Game>();
