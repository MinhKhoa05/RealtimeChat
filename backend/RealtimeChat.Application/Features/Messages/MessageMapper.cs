using RealtimeChat.Application.Features.Calls;
using RealtimeChat.Application.Features.Media;
using RealtimeChat.Domain.Entities;
using RealtimeChat.Domain.Enums;

namespace RealtimeChat.Application.Features.Messages;

public static class MessageMapper
{
    public static MessageResponse ToResponse(Message message)
    {
        var isRecalled = message.RecalledAt.HasValue;

        return new MessageResponse
        {
            Id = message.Id,
            ConversationId = message.ConversationId,
            SenderId = message.SenderId,
            Type = message.Type,
            Content = isRecalled ? null : message.Content,
            CreatedAt = message.CreatedAt,
            IsRecalled = isRecalled,

            Payload = isRecalled ? null : MapPayload(message),

            MentionUserIds = message.Mentions.Select(x => x.UserId).ToList()
        };
    }

    private static object? MapPayload(Message message) =>
        message.Type switch
        {
            MessageType.Media when message.Media is not null =>
                MediaMapper.ToResponse(message.Media),

            MessageType.Call when message.Call is not null =>
                new CallResponse
                {
                    Id = message.Call.Id,
                    Type = message.Call.Type,
                    Status = message.Call.Status,
                    CreatedAt = message.Call.CreatedAt,
                    Duration = message.Call.Duration
                },

            _ => null
        };
}