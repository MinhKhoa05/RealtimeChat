using Microsoft.EntityFrameworkCore;
using RealtimeChat.Domain.Entities;

namespace RealtimeChat.Infrastructure.Persistence.Mongo;

public class MongoDbContext : DbContext
{
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ChatMessageConfiguration());
    }
}
