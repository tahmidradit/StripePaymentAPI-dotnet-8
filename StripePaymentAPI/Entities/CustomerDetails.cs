namespace StripePaymentAPI.Entities;

public class CustomerDetails
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public string CVC { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public long PaymentAmount { get; set; } 
}
