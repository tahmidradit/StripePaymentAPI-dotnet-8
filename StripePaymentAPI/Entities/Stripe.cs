namespace StripePaymentAPI.Entities;

public class Stripe
{
    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
}
