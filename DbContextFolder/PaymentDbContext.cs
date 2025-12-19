using Microsoft.EntityFrameworkCore;
using PaymentgateWayMicroservice.Models;

namespace PaymentgateWayMicroservice.DbContextFolder
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
        {
        }

        public DbSet<Payment> Payments { get; set; }
    }
}
