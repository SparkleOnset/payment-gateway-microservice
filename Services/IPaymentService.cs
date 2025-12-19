namespace PaymentgateWayMicroservice.Services
{
    using PaymentgateWayMicroservice.Models;
    using static PaymentgateWayMicroservice.Models.PaymentRequestDTO;

    public interface IPaymentService
    {
        Task<Payment> CreateOrderAsync(CreateOrderRequestDto payment);
        Task<Payment> ProcessPaymentAsync(string orderId);
        Task<Payment> GetPaymentStatusAsync(string orderId);
    }

}
