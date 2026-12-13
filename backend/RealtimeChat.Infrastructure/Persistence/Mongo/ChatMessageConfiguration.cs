using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.Bson;
using MongoDB.EntityFrameworkCore.Extensions;
using RealtimeChat.Domain.Entities;

namespace RealtimeChat.Infrastructure.Persistence.Mongo;

public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToCollection("messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion<ObjectId>()
            .ValueGeneratedOnAdd();

        builder.OwnsOne(x => x.Payload, payload =>
        {
            payload.OwnsOne(p => p.Text);
            payload.OwnsOne(p => p.System);
            payload.OwnsOne(p => p.Media);
            payload.OwnsOne(p => p.Call);
        });

        builder.HasIndex(x => new { x.ConversationId, x.Id });
    }
}
