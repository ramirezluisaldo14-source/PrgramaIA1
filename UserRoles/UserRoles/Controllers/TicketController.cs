using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UserRoles.Data;
using UserRoles.Models;
using UserRoles.ViewModels;

namespace UserRoles.Controllers;
[Authorize]
public class TicketController(AppDbContext db, UserManager<Users> users) : Controller
{
    private string? CurrentId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private async Task Prepare() { ViewBag.Statuses = new SelectList(await db.TicketStatus.OrderBy(x=>x.Name).ToListAsync(), "Id", "Name"); ViewBag.Priorities = new SelectList(await db.PriorityTicket.OrderBy(x=>x.Name).ToListAsync(), "Id", "Name"); ViewBag.Admins = new SelectList(await users.GetUsersInRoleAsync("Admin"), "Id", "Email"); }
    [Authorize(Roles="User")] public async Task<IActionResult> MyTickets() => View(await db.Tickets.Include(x=>x.Status).Include(x=>x.Priority).Where(x=>x.CreatedById==CurrentId).OrderByDescending(x=>x.CreatedAT).ToListAsync());
    [Authorize(Roles="User"), HttpGet] public IActionResult CreateUserTicket() => View(new CreateUserTicketViewModel());
    [Authorize(Roles="User"), HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> CreateUserTicket(CreateUserTicketViewModel model) { if (!ModelState.IsValid) return View(model); db.Tickets.Add(new Ticket { TicketNumber=$"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}", Title=model.Title, Description=model.Description, CreatedById=CurrentId }); await db.SaveChangesAsync(); return RedirectToAction(nameof(MyTickets)); }
    [Authorize(Roles="Admin,User")] public async Task<IActionResult> Index() => View(await db.Tickets.Include(x=>x.Status).Include(x=>x.Priority).Include(x=>x.AssignedTo).OrderByDescending(x=>x.CreatedAT).ToListAsync());
    [Authorize(Roles="Admin,User")] public async Task<IActionResult> Details(int id) { var t=await db.Tickets.Include(x=>x.Status).Include(x=>x.Priority).Include(x=>x.CreatedBy).Include(x=>x.AssignedTo).Include(x=>x.ResolvedBy).Include(x=>x.ClosedBy).FirstOrDefaultAsync(x=>x.Id==id); return t is null?NotFound():View(t); }
    [Authorize(Roles="Admin"), HttpGet] public async Task<IActionResult> Create() { await Prepare(); return View(new Ticket()); }
    [Authorize(Roles="Admin"), HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Ticket ticket) { if (!ModelState.IsValid) { await Prepare(); return View(ticket); } ticket.TicketNumber=string.IsNullOrWhiteSpace(ticket.TicketNumber)?$"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}":ticket.TicketNumber; db.Add(ticket); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [Authorize(Roles="Admin"), HttpGet] public async Task<IActionResult> Edit(int id) { var t=await db.Tickets.FindAsync(id); if(t is null)return NotFound(); await Prepare(); return View(t); }
    [Authorize(Roles="Admin"), HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Ticket input) { var t=await db.Tickets.FindAsync(id); if(t is null)return NotFound(); if(!ModelState.IsValid){await Prepare();return View(input);} t.Title=input.Title;t.Description=input.Description;t.StatusId=input.StatusId;t.PriorityId=input.PriorityId;t.AssignedToId=input.AssignedToId;t.DueDate=input.DueDate;t.UpdateAT=DateTime.UtcNow;await db.SaveChangesAsync();return RedirectToAction(nameof(Index)); }
    [Authorize(Roles="Admin"), HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id) { var t=await db.Tickets.FindAsync(id); if(t is not null){db.Remove(t);await db.SaveChangesAsync();} return RedirectToAction(nameof(Index)); }
}
