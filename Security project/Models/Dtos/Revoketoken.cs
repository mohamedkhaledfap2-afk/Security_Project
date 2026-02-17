using System.ComponentModel.DataAnnotations;

namespace Security_project.Models.Dtos
{
    public class Revoketoken
    {
        [Required]
        public string Token { get; set; }
    }
}
