using Microsoft.AspNetCore.Identity;

namespace StripePaymentAPI.Data
{
    public class ApplicationUser 
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
