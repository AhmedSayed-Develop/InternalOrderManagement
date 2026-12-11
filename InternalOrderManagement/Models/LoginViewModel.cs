using System.ComponentModel.DataAnnotations;

namespace InternalOrderManagement.Models;

public class LoginViewModel
{
    [Required, MaxLength(50)]
    public string UserName { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = false;
}
