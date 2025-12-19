namespace PaymentgateWayMicroservice.Models
{
    public class Payment
    {

        public int Id { get; set; } = 0;
        public string OrderId { get; set; } = "";        // Your system order id
        public string CfOrderId { get; set; } = "";        // Cashfree order id
        public string CustomerId { get; set; } = "";
       
        public decimal Amount { get; set; } = 0;
        public string Status { get; set; } = "";           // ACTIVE / PAID / FAILED / EXPIRED
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string payment_session_id { get; set; } = "";
    }
}

