using System.ComponentModel.DataAnnotations;

namespace Bruktborsen.Client.Models;

public class RegistrationDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MinLength(8, ErrorMessage ="Passord må være minst 8 tegn med et spesialtegn.")]
    public string Password { get; set; } = string.Empty;
}