using RealtimeChat.Domain.Enums;
using RealtimeChat.Domain.Exceptions;
using RealtimeChat.Domain.ValueObjects;

namespace RealtimeChat.Domain.Entities;

public class ChatMessage
{
    public string Id { get; private set; } = null!;
    public long ConversationId { get; private set; }
    public long? SenderId { get; private set; }

    public MessageType Type { get; private set; }
    public MessagePayload? Payload { get; private set; }

    public string? ReplyToMessageId { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? RecalledAt { get; private set; }

    private static readonly TimeSpan RecallWindow = TimeSpan.FromMinutes(15);

    private ChatMessage() { }

    public static ChatMessage Create(
        long conversationId,
        long senderId,
        MessagePayload payload,
        ChatMessage? replyTo = null)
    {
        var type = payload.ResolveType();

        if (type == MessageType.System)
            throw new DomainException("Use CreateSystem for system messages.");

        return new ChatMessage
        {
            ConversationId = conversationId,
            SenderId = senderId,
            Type = type,
            Payload = payload,
            ReplyToMessageId = ResolveReplyId(conversationId, type, replyTo),
        };
    }

    public static ChatMessage CreateSystem(
        long conversationId,
        SystemMessageType action,
        long actorId,
        long? targetUserId = null)
    {
        return new ChatMessage
        {
            ConversationId = conversationId,
            Type = MessageType.System,
            Payload = MessagePayload.FromSystem(action, actorId, targetUserId),
        };
    }

    public bool Recall(long actorId, DateTime now)
    {
        if (actorId != SenderId)
            throw new ForbiddenDomainException();

        if (RecalledAt.HasValue)
            return false;

        if (Type is MessageType.System or MessageType.Call)
            throw new DomainException("This message type cannot be recalled.");

        if (now > CreatedAt.Add(RecallWindow))
            throw new DomainException("Message can no longer be recalled.");

        Payload = null;
        RecalledAt = now;
        return true;
    }

    private static string? ResolveReplyId(long conversationId, MessageType currentType, ChatMessage? replyTo)
    {
        if (replyTo is null)
            return null;

        if (currentType == MessageType.Call)
            throw new DomainException("Call message cannot reply to another message.");

        if (replyTo.ConversationId != conversationId)
            throw new DomainException("Cannot reply to a message in another conversation.");

        if (replyTo.Type == MessageType.System)
            throw new DomainException("Cannot reply to a system message.");

        return replyTo.Id;
    }
}
