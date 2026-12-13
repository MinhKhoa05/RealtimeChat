using RealtimeChat.Domain.Entities;
using RealtimeChat.Domain.Enums;
using RealtimeChat.Domain.Exceptions;

namespace RealtimeChat.Domain.ValueObjects;

public class MessagePayload
{
    public TextPayload? Text { get; private set; }
    public SystemPayload? System { get; private set; }
    public MediaPayload? Media { get; private set; }
    public CallPayload? Call { get; private set; }

    private MessagePayload() { }

    public static MessagePayload FromText(string content, IEnumerable<long>? mentionUserIds = null) =>
        new() { Text = TextPayload.Create(content, mentionUserIds) };

    public static MessagePayload FromSystem(SystemMessageType action, long actorId, long? targetUserId = null) =>
        new() { System = new SystemPayload(action, actorId, targetUserId) };

    public static MessagePayload FromMedia(Media media) =>
        new() { Media = MediaPayload.From(media) };

    public static MessagePayload FromCall(Call call) =>
        new() { Call = CallPayload.From(call) };

    internal MessageType ResolveType() => this switch
    {
        { Text: not null } => MessageType.Text,
        { System: not null } => MessageType.System,
        { Media: not null } => MessageType.Media,
        { Call: not null } => MessageType.Call,
        _ => throw new DomainException("Invalid message payload.")
    };
}

public record TextPayload(string Content, IReadOnlyList<long> MentionUserIds)
{
    public static string MentionToken(long userId) => $"<@{userId}>";

    public static TextPayload Create(string content, IEnumerable<long>? mentionUserIds = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Message content cannot be empty.");

        var mentions = mentionUserIds?.Distinct()
            .Where(id => content.Contains(MentionToken(id), StringComparison.Ordinal))
            .ToList() ?? [];

        return new TextPayload(content, mentions);
    }
}

public record SystemPayload(SystemMessageType Action, long ActorId, long? TargetUserId = null);

public record MediaPayload(Guid PublicId, string OriginalName, string ContentType, long Size, string StorageKey)
{
    public static MediaPayload From(Media media) =>
        new(media.PublicId, media.OriginalName, media.ContentType, media.Size, media.StorageKey);
}

public record CallPayload(long CallId, CallType CallType, CallStatus Status, TimeSpan? Duration)
{
    public static CallPayload From(Call call) =>
        new(call.Id, call.Type, call.Status, call.Duration);
}
