using System.ComponentModel.DataAnnotations;

namespace Security_project.Models.Dtos
{
    public class RegisterModel
    {
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }
        [Required]
        public string confirmPassword { get; set; }
        [Required]
        public string email { get; set; }
    }
}
