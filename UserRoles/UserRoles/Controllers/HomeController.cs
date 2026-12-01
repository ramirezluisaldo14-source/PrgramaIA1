using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserRoles.Models;

namespace UserRoles.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
    [Authorize] public IActionResult Privacy() => View();
    [Authorize(Roles = "Admin")] public IActionResult Admin() => View();
    [Authorize(Roles = "User")] public IActionResult GetUser() => View("User");
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
