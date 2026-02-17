using System.ComponentModel.DataAnnotations;

namespace Security_project.Models.Dtos
{
    public class AuthModel
    {
        [Required]
        public string Role { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Email { get; set; }
    }
}
