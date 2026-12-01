using System.ComponentModel.DataAnnotations;
namespace UserRoles.ViewModels;
public class ChangePasswordViewModel { [Required, EmailAddress] public string Email { get; set; } = string.Empty; [Required, StringLength(40, MinimumLength = 8), DataType(DataType.Password)] public string NewPassword { get; set; } = string.Empty; [Required, Compare(nameof(NewPassword)), DataType(DataType.Password)] public string ConfirmNewPassword { get; set; } = string.Empty; }
