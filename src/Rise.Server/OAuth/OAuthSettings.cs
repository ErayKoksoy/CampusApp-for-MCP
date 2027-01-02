namespace Rise.Server.OAuth;

// Addresses and rights used by our login setup.
public static class OAuthSettings
{
    public const string McpServer = "http://localhost:5100/mcp";
    public const string Api = "https://localhost:5001/api";

    public const string LessonsRead = "lessons.read";
    public const string DeadlinesRead = "deadlines.read";
    public const string NotificationsRead = "notifications.read";
    public const string AbsencesRead = "absences.read";

    public static readonly string[] AllScopes =
        [LessonsRead, DeadlinesRead, NotificationsRead, AbsencesRead];

    // The only API routes that accept tokens, with the right each one needs.
    public static readonly Dictionary<string, string> TokenRoutes = new()
    {
        ["/api/lessons/next"] = LessonsRead,
        ["/api/lessons"] = LessonsRead,
        ["/api/deadlines"] = DeadlinesRead,
        ["/api/notifications/mine"] = NotificationsRead,
        ["/api/absences/{Day}"] = AbsencesRead
    };
}
