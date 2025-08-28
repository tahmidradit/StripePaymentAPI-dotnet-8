using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stripe;
using StripePaymentAPI.Entities;

namespace StripePaymentAPI.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<CustomerDetails> CustomerDetails { get; set; }
        public DbSet<User> Users { get; set; }
    }   
}
