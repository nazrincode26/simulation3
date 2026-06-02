using Microsoft.AspNetCore.Identity;

namespace simulation3.Models
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; }
        public string SurName { get; set; }
    }
}
