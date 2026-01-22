using System.ComponentModel.DataAnnotations;

public class LoginVM
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, MaxLength(256), MinLength(8), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
