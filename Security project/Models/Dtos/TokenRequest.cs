using System.ComponentModel.DataAnnotations;

namespace Security_project.Models.Dtos
{
    public class TokenRequest
    {
        [Required] 
        public string Token { get; set; }
        [Required]
        public string RefreshToken { get; set; }
    }
}
