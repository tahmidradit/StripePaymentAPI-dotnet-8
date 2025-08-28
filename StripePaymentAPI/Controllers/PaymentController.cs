using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using StripePaymentAPI.Data;
using StripePaymentAPI.Entities;


namespace StripePaymentAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : Controller 
{
    private readonly Entities.Stripe stripe;
    private readonly CustomerService customerService;
    private readonly ProductService productService;
    private readonly ApplicationDbContext context;

    public PaymentController(IOptions<StripePaymentAPI.Entities.Stripe> stripe, CustomerService customerService, ProductService productService, ApplicationDbContext context)
    {
        this.stripe = stripe.Value;
        this.customerService = customerService;
        this.productService = productService;
        this.context = context;
    }

    [HttpPost("MakePayment")]
    public async Task<IActionResult> MakePayment([FromBody] CustomerDetails customerDetails)
    {
        StripeConfiguration.ApiKey = stripe.SecretKey;

        var options = new  Stripe.Checkout.SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> {"card"},
            LineItems = new List<SessionLineItemOptions> 
            { 
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        //UnitAmount = Convert.ToInt32(amount) * 100,
                        UnitAmount = customerDetails.PaymentAmount * 100,
                        //UnitAmount = amount ,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Premium Subscription",
                            Description = "Valid for 1 month"
                        }
                    },
                    Quantity = 1
                }
            },
            
            Mode = "payment",
            SuccessUrl = "https://www.kablooe.com/payment_successful/",
            CancelUrl = "http://localhost:4200/cancel"
        };

        var service = new Stripe.Checkout.SessionService();
        Stripe.Checkout.Session session = service.Create(options);
        var redirectUrl = new { redirectUrl = session.Url };
        //Sendmail("tahmidradit@gmail.com", "Payment Successful Notification");
        ///////
        User users = new User();
        users.isSubscribedPremium = true;
        users.CustomerName = customerDetails.Name;
        users.Email = customerDetails.Email;
        users.Password = customerDetails.Password;
        await context.CustomerDetails.AddAsync(customerDetails);
        await context.Users.AddAsync(users);
        await context.SaveChangesAsync();

        return Ok(redirectUrl);
    }

    [HttpPost("SignIn")]
    public IActionResult SignIn([FromBody] User user)
    {
        var validateLogin = context.Users.SingleOrDefault(m => m.Email == user.Email && m.Password == user.Password);

        if (validateLogin != null)
        {
            // Logged In   
            return Ok(new { validateLogin });
        }
        else
        {
            // Failed to login
             
            return NotFound("No User Found or Wrong Credentials Entered");
        }
    }

    //public void SendMail(string mailTo, string subject)
    //{
    //    var message = new MimeKit.MimeMessage();
    //    message.From.Add(new MimeKit.MailboxAddress("Rapid", "janet72@ethereal.email"));
    //    message.To.Add(new MimeKit.MailboxAddress("Recipient", mailTo));
    //    message.Subject = subject;
    //    message.Body = new MimeKit.TextPart("plain") { Text = "Your test payment has been completed successfully" };

    //    using var client = new SmtpClient();
    //    client.Connect("smtp.ethereal.email", 587, MailKit.Security.SecureSocketOptions.StartTls);
    //    client.Authenticate("janet72@ethereal.email", "EprUfvYtEv321xnZMF");
    //    client.Send(message);
    //    client.Disconnect(true);
    //}

}
