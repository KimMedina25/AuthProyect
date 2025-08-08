using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos
{
    public class ResetPasswordDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Token { get; set; } = string.Empty;
        
        [Required]
        public string newPassword { get; set; } = string.Empty;
    }
}
