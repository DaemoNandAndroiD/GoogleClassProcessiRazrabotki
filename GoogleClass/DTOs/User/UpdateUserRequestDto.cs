using System.ComponentModel.DataAnnotations;

namespace GoogleClass.DTOs.User;

public class UpdateUserRequestDto
{
    [Required]
    public string Credentials { get; set; }
}