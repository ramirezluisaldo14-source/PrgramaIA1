using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRoles.Data;
using UserRoles.Models;
namespace UserRoles.Controllers;
[Authorize(Roles="Admin")]
public class TicketStatusController(AppDbContext db) : Controller
{
 public async Task<IActionResult> Index()=>View(await db.TicketStatus.OrderBy(x=>x.Name).ToListAsync());
 public IActionResult Create()=>View(new TicketStatus());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Create(TicketStatus model){if(!ModelState.IsValid)return View(model);db.Add(model);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult>Edit(string id){var m=await db.TicketStatus.FindAsync(id);return m is null?NotFound():View(m);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Edit(string id,TicketStatus input){var m=await db.TicketStatus.FindAsync(id);if(m is null)return NotFound();if(!ModelState.IsValid)return View(input);m.Name=input.Name;m.UpdatedAt=DateTime.UtcNow;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Delete(string id){var m=await db.TicketStatus.FindAsync(id);if(m is not null){db.Remove(m);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
