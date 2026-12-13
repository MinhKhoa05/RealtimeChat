using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using RealtimeChat.Application.Interfaces;
using RealtimeChat.Infrastructure.Persistence;
using RealtimeChat.Infrastructure.Persistence.Mongo;
using RealtimeChat.Infrastructure.Security;
using RealtimeChat.Infrastructure.Presence;
using RealtimeChat.Infrastructure.Caching;
using RealtimeChat.Infrastructure.Storage;
using RealtimeChat.Infrastructure.Routings;

namespace RealtimeChat.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Persistence - MariaDB
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.0.0-mariadb"));
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // Persistence - MongoDB
        var mongoConnectionString = configuration.GetConnectionString("MongoConnection")
            ?? throw new InvalidOperationException("MongoConnection is not configured.");

        var mongoUrl = new MongoUrl(mongoConnectionString);
        if (string.IsNullOrWhiteSpace(mongoUrl.DatabaseName))
            throw new InvalidOperationException("MongoConnection must include a database name.");

        services.AddDbContext<MongoDbContext>(options =>
        {
            options.UseMongoDB(mongoConnectionString, mongoUrl.DatabaseName);
        });

        // Security
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();

        // Presence
        services.AddSingleton<IPresenceTracker, InMemoryPresenceTracker>();

        // Caching
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, InMemoryCacheService>();

        // Storage
        services.AddScoped<IFileStorage>(_ => new LocalFileStorage("/data/media"));

        // Routings
        services.AddScoped<IRoutingService, RoutingService>();

        return services;
    }
}