using Microsoft.AspNetCore.Identity;

namespace MVC_EXAM_16.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
