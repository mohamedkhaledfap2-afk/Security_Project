using Microsoft.AspNetCore.Identity;
using Security_project.Models.Entities;

namespace Security_project.Model.Entities
{
    public class Appuser : IdentityUser
    {
        public ICollection<RefreshToken> refreshTokens { get; set; } 
            = new List<RefreshToken>();
    }
}
 