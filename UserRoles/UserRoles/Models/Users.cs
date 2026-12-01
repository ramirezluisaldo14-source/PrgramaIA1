using Microsoft.AspNetCore.Identity;

namespace UserRoles.Models;

public class Users : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Ticket> CreatedTickets { get; set; } = [];
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<Ticket> ResolvedTickets { get; set; } = [];
    public ICollection<Ticket> ClosedTickets { get; set; } = [];
}
