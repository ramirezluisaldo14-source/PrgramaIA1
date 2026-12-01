using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRoles.Data;
using UserRoles.DTOs.Tickets;
using UserRoles.Models;

namespace UserRoles.Controllers.Api;
[ApiController, Route("api/tickets"), Authorize(AuthenticationSchemes = "Bearer")]
public class TicketsController(AppDbContext db) : ControllerBase
{
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private IQueryable<Ticket> Mine => db.Tickets.Include(t => t.Status).Include(t => t.Priority).Where(t => t.CreatedById == UserId);
    private static TicketResponse Map(Ticket t) => new() { Id=t.Id, TicketNumber=t.TicketNumber, Title=t.Title, Description=t.Description, StatusId=t.StatusId, StatusName=t.Status?.Name, PriorityId=t.PriorityId, PriorityName=t.Priority?.Name, CreatedAt=t.CreatedAT, DueDate=t.DueDate };
    [HttpGet] public async Task<ActionResult<IEnumerable<TicketResponse>>> Get() => Ok((await Mine.OrderByDescending(t => t.CreatedAT).ToListAsync()).Select(Map));
    [HttpGet("{id:int}")] public async Task<ActionResult<TicketResponse>> Get(int id) { if (UserId is null) return Unauthorized(); var t = await Mine.FirstOrDefaultAsync(x => x.Id == id); return t is null ? NotFound() : Ok(Map(t)); }
    [HttpPost] public async Task<ActionResult<TicketResponse>> Post(CreateTicketRequest request) { if (UserId is null) return Unauthorized(); if (!ModelState.IsValid) return ValidationProblem(ModelState); var ticket = new Ticket { TicketNumber = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}", Title=request.Title, Description=request.Description, StatusId=request.StatusId, PriorityId=request.PriorityId, DueDate=request.DueDate, CreatedById=UserId }; db.Tickets.Add(ticket); await db.SaveChangesAsync(); await db.Entry(ticket).Reference(x => x.Status).LoadAsync(); await db.Entry(ticket).Reference(x => x.Priority).LoadAsync(); return CreatedAtAction(nameof(Get), new { id=ticket.Id }, Map(ticket)); }
}
