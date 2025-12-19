using Microsoft.AspNetCore.Mvc;
using PaymentgateWayMicroservice.Services;
using static PaymentgateWayMicroservice.Models.PaymentRequestDTO;
using static PaymentgateWayMicroservice.Models.PaymentResponseDTO;

namespace PaymentgateWayMicroservice.Controllers
{
    [ApiController]
    [Route("Api/Payment")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto payment)
        {
            var result = await _paymentService.CreateOrderAsync(payment);
            return Ok(result);
        }

        [HttpPost("ProcessPayment")]
        public async Task<IActionResult> ProcessPayment(string orderId)
        {
            var result = await _paymentService.ProcessPaymentAsync(orderId);
            return Ok(result);
        }

        [HttpGet("GetPaymentStatus")]
        public async Task<IActionResult> GetPaymentStatus(string orderId)
        {
            var result = await _paymentService.GetPaymentStatusAsync(orderId);
            return Ok(result);
        }

    }
}
