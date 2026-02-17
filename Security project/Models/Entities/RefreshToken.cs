using Security_project.Model.Entities;
using System.Globalization;

namespace Security_project.Models.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string userId { get; set; }
        public string Token { get; set; }
        public bool isrevoked { get; set; }
        public bool isused { get; set; }
        public Appuser USER { get; set; }
        public DateTime Addeddate { get; set; } = DateTime.UtcNow;
        public DateTime Expirydate { get; set; }
    }
}
