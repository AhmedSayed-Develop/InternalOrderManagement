using System.ComponentModel.DataAnnotations;

namespace InternalOrderManagement.Models;

public class RegisterViewModel
{
    [Required, MaxLength(50)]
    
    public string UserName { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
   
    public string ConfirmPassword { get; set; } = string.Empty;
}
