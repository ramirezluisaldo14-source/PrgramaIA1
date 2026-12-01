namespace UserRoles.Commands;
public static class CommandRunner
{
    public static string TicketNumber() => $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
}
