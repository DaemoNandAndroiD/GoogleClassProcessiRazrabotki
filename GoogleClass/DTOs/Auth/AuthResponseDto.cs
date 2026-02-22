using System.ComponentModel.DataAnnotations;

namespace GoogleClass.DTOs.Auth;

public class AuthResponseDto
{
    [Required]
    public string AccessToken { get; set; } = null!;

    [Required]
    public string RefreshToken { get; set; } = null!;
}