using System.ComponentModel.DataAnnotations;

namespace StripePaymentAPI.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool isSubscribedPremium { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
