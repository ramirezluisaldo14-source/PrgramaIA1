using System.ComponentModel.DataAnnotations;
namespace UserRoles.ViewModels;
public class VerifyEmailViewModel { [Required, EmailAddress] public string Email { get; set; } = string.Empty; }
