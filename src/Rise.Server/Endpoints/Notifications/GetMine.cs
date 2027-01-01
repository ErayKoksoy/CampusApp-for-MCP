using Rise.Shared.Identity;
using Rise.Shared.Notifications;

namespace Rise.Server.Endpoints.Notifications;

// Your own notifications. Who you are comes from your login, not from the address.
public class GetMine(INotificationService notificationService)
    : EndpointWithoutRequest<Result<NotificationResponse.Index>>
{
    public override void Configure()
    {
        Get("/api/notifications/mine");
        Roles(AppRoles.Student);
    }

    public override Task<Result<NotificationResponse.Index>> ExecuteAsync(CancellationToken ct)
    {
        var request = new NotificationRequest.GetForUser
        {
            UserId = int.Parse(User.FindFirst("Id")!.Value),
            Take = 20
        };
        return notificationService.GetUserNotificationsAsync(request, ct);
    }
}
