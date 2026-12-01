using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserRoles.Models;
using UserRoles.ViewModels;

namespace UserRoles.Controllers;

public class AccountController(SignInManager<Users> signInManager, UserManager<Users> userManager) : Controller
{
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { });
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    { if (!ModelState.IsValid) return View(model); var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, true); if (result.Succeeded) return Redirect(returnUrl ?? Url.Action("Index", "Home")!); ModelState.AddModelError(string.Empty, result.IsLockedOut ? "Cuenta bloqueada temporalmente." : "Credenciales incorrectas."); return View(model); }
    [HttpGet] public IActionResult Register() => View(new RegisterViewModel());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterViewModel model)
    { if (!ModelState.IsValid) return View(model); var user = new Users { UserName = model.Email, Email = model.Email, FullName = model.Name, EmailConfirmed = true }; var result = await userManager.CreateAsync(user, model.Password); if (result.Succeeded) { await userManager.AddToRoleAsync(user, "User"); return RedirectToAction(nameof(Login)); } foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description); return View(model); }
    [HttpGet] public IActionResult VerifyEmail() => View(new VerifyEmailViewModel());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model) { if (!ModelState.IsValid) return View(model); var user = await userManager.FindByEmailAsync(model.Email); if (user is null) { ModelState.AddModelError(string.Empty, "No existe el usuario."); return View(model); } return RedirectToAction(nameof(ChangePassword), new { email = user.Email }); }
    [HttpGet] public IActionResult ChangePassword(string email) => View(new ChangePasswordViewModel { Email = email });
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model) { if (!ModelState.IsValid) return View(model); var user = await userManager.FindByEmailAsync(model.Email); if (user is null) { ModelState.AddModelError(string.Empty, "Usuario no encontrado."); return View(model); } var result = await userManager.RemovePasswordAsync(user); if (result.Succeeded) result = await userManager.AddPasswordAsync(user, model.NewPassword); if (result.Succeeded) return RedirectToAction(nameof(Login)); foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description); return View(model); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await signInManager.SignOutAsync(); return RedirectToAction("Index", "Home"); }
}
