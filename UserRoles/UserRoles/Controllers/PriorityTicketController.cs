using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRoles.Data;
using UserRoles.Models;
namespace UserRoles.Controllers;
[Authorize(Roles="Admin")]
public class PriorityTicketController(AppDbContext db) : Controller
{
 public async Task<IActionResult> Index()=>View(await db.PriorityTicket.OrderBy(x=>x.Name).ToListAsync());
 public IActionResult Create()=>View(new PriorityTicket());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Create(PriorityTicket model){if(!ModelState.IsValid)return View(model);db.Add(model);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult>Edit(int id){var m=await db.PriorityTicket.FindAsync(id);return m is null?NotFound():View(m);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Edit(int id,PriorityTicket input){var m=await db.PriorityTicket.FindAsync(id);if(m is null)return NotFound();if(!ModelState.IsValid)return View(input);m.Name=input.Name;m.UpdatedAt=DateTime.UtcNow;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult>Delete(int id){var m=await db.PriorityTicket.FindAsync(id);if(m is not null){db.Remove(m);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
