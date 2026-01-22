using Microsoft.AspNetCore.Identity;

namespace Dewi.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
