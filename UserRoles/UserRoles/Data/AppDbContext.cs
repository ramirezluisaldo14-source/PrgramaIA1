using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserRoles.Models;

namespace UserRoles.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Users>(options)
{
    public DbSet<TicketStatus> TicketStatus => Set<TicketStatus>();
    public DbSet<PriorityTicket> PriorityTicket => Set<PriorityTicket>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Users>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<Users>().Property(x => x.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<TicketStatus>().ToTable("TicketStatus").HasIndex(x => x.Name).IsUnique();
        builder.Entity<TicketStatus>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<TicketStatus>().Property(x => x.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<PriorityTicket>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<PriorityTicket>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<PriorityTicket>().Property(x => x.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<Ticket>().ToTable("Tickets").HasIndex(x => x.TicketNumber).IsUnique();
        builder.Entity<Ticket>().Property(x => x.CreatedAT).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<Ticket>().HasOne(x => x.Status).WithMany(x => x.Tickets).HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Ticket>().HasOne(x => x.Priority).WithMany(x => x.Tickets).HasForeignKey(x => x.PriorityId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Ticket>().HasOne(x => x.CreatedBy).WithMany(x => x.CreatedTickets).HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<Ticket>().HasOne(x => x.AssignedTo).WithMany(x => x.AssignedTickets).HasForeignKey(x => x.AssignedToId).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<Ticket>().HasOne(x => x.ResolvedBy).WithMany(x => x.ResolvedTickets).HasForeignKey(x => x.ResolvedById).OnDelete(DeleteBehavior.NoAction);
        builder.Entity<Ticket>().HasOne(x => x.ClosedBy).WithMany(x => x.ClosedTickets).HasForeignKey(x => x.ClosedById).OnDelete(DeleteBehavior.NoAction);
    }
}
