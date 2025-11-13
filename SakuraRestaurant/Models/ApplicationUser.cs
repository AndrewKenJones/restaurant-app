using Microsoft.AspNetCore.Identity;

namespace SakuraRestaurant.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Order>? Orders { get; set; }
    }
}
