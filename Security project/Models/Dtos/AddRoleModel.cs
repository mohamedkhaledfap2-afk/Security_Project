using System.ComponentModel.DataAnnotations;

namespace Security_project.Models.Dtos
{
    public class AddRoleModel
    {
        [Required]
        public string role { get; set; }
        [Required]
        public string Email { get; set; }

    }
}
