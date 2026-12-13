using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealtimeChat.Infrastructure.Persistence.Mongo;

namespace RealtimeChat.Infrastructure.Persistence;

public static class DatabaseExtensions
{
    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();

        var mongo = scope.ServiceProvider
            .GetRequiredService<MongoDbContext>();

        await mongo.Database.EnsureCreatedAsync();
    }
}