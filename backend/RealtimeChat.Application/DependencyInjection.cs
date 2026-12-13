using Microsoft.Extensions.DependencyInjection;
using RealtimeChat.Application.Features.Auth;
using RealtimeChat.Application.Features.Relationships;
using RealtimeChat.Application.Features.Users;
using RealtimeChat.Application.Features.Conversations;
using RealtimeChat.Application.Features.Presence;
using RealtimeChat.Application.Features.Messages;
using RealtimeChat.Application.Features.Media;
using RealtimeChat.Application.Features.Calls;

namespace RealtimeChat.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAuth();
        services.AddCall();
        services.AddConversations();
        services.AddMedia();
        services.AddMessages();
        services.AddPresence();
        services.AddRelationships();
        services.AddUsers();

        return services;
    }
}