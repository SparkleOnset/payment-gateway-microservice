namespace PaymentgateWayMicroservice.Services
{
    using Microsoft.EntityFrameworkCore;
    using PaymentgateWayMicroservice.Models;
    using PaymentgateWayMicroservice.Config;
    using PaymentgateWayMicroservice.DbContextFolder;
    using static PaymentgateWayMicroservice.Models.PaymentRequestDTO;
    using Microsoft.AspNetCore.Http.HttpResults;

    public class PaymentService : IPaymentService
    {
        private readonly CashFreeService _cashFreeService;
        private readonly PaymentDbContext _db;
        

        public PaymentService(CashFreeService cashFreeService, PaymentDbContext db)
        {
            _cashFreeService = cashFreeService;
            _db = db;
        }

        public async Task<Payment> CreateOrderAsync(CreateOrderRequestDto payment)
        {
            // Call CashFreeService to create order in sandbox
            var cfResponse = await _cashFreeService.CreateOrder(payment);

            // Save in local DB
            var paymentEntity = new Payment
            {

                CustomerId = cfResponse.CustomerId,
                OrderId = cfResponse.OrderId,
                Amount = cfResponse.Amount,
                CfOrderId = cfResponse.CfOrderId,
                Status = cfResponse.Status, // ACTIVE
                CreatedAt = DateTime.Now,
                payment_session_id = cfResponse.Paymentsessionid

            };
            _db.Payments.Add(paymentEntity);
            await _db.SaveChangesAsync();

            return paymentEntity;
        }

        public async Task<Payment> ProcessPaymentAsync(string orderId)
        {
            // Get local payment record
            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);
            if (payment == null) throw new Exception("Order not found");

            // Simulate / trigger payment
            var cfStatus = await _cashFreeService.ProcessPayment(payment.CfOrderId);

            // Update DB
            payment.Status = cfStatus;
            payment.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();

            return payment;
        }

        public async Task<Payment> GetPaymentStatusAsync(string orderId)
        {
            // Fetch local DB record
            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);
            if (payment == null) throw new Exception("Order not found");

            // Sync with Cashfree
            var cfStatus = await _cashFreeService.GetPaymentStatus(payment.OrderId);
            payment.Status = cfStatus;
            payment.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();

            return payment;
        }
    }

}
