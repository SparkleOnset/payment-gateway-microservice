namespace PaymentgateWayMicroservice.Models
{
    public class PaymentRequestDTO
    {
        public class CreateOrderRequestDto
        {
            public string OrderId { get; set; }
            public decimal Amount { get; set; }
            public string Currency { get; set; } = "INR";

            public string CustomerId { get; set; }
            public string CustomerName { get; set; }
            public string CustomerEmail { get; set; }
            public string CustomerPhone { get; set; }
        }



    }
}
