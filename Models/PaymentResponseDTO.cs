namespace PaymentgateWayMicroservice.Models
{
    public class PaymentResponseDTO
    {

        public class PaymentStatusDto
        {
            public string OrderId { get; set; }
            public string CfOrderId { get; set; }
            public string Status { get; set; }
            public decimal Amount { get; set; }
            public string CustomerId { get; set; }
            public string Paymentsessionid { get; set; }
        }

    }
}
