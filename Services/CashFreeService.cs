using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;
using PaymentgateWayMicroservice.Config;
using static PaymentgateWayMicroservice.Models.PaymentRequestDTO;
using static PaymentgateWayMicroservice.Models.PaymentResponseDTO;
using System.Net;
using Microsoft.AspNetCore.Http;

namespace PaymentgateWayMicroservice.Services
{
    public class CashFreeService
    {

        private readonly CashFreesettings _settings;
        private readonly HttpClient _client;

        public CashFreeService(IOptions<CashFreesettings> options, IHttpClientFactory factory)
        {
            _settings = options.Value;
            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Add("x-client-id", _settings.AppId);
            _client.DefaultRequestHeaders.Add("x-client-secret", _settings.SecretKey);
            _client.DefaultRequestHeaders.Add("x-api-version", "2025-01-01");
        }

        public async Task<PaymentStatusDto> CreateOrder(CreateOrderRequestDto payment)
        {
            var payload = new
            {
                order_id = payment.OrderId,
                order_amount = payment.Amount,
                order_currency = "INR",
                customer_details = new
                {
                    customer_id = payment.CustomerId,
                    customer_name = payment.CustomerName,
                    customer_email = payment.CustomerEmail,
                    customer_phone = payment.CustomerPhone
                }
            };

            var baseUrl = _settings.BaseUrl;    
            var endpoint = "orders";

            var fullUrl = new Uri(new Uri(baseUrl), endpoint);
          


            var response = await _client.PostAsync(fullUrl,
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));


            //var response = new HttpResponseMessage(HttpStatusCode.OK)
            //{
            //    Content = new StringContent(hardcodedJson, Encoding.UTF8, "application/json")
            //};

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = doc.RootElement;

            // Map values manually to DTO
            var result = new PaymentStatusDto
            {
                OrderId = root.GetProperty("order_id").GetString(),
                CfOrderId = root.GetProperty("cf_order_id").GetString(),
                Status = root.GetProperty("order_status").GetString(),
                Amount = root.GetProperty("order_amount").GetDecimal(),
                CustomerId = root.GetProperty("customer_details").GetProperty("customer_id").GetString(),
                Paymentsessionid = root.GetProperty("payment_session_id").GetString()
            };



            response.EnsureSuccessStatusCode();
            //var result = JsonSerializer.Deserialize<PaymentStatusDto>(await response.Content.ReadAsStringAsync());


            return result;
        }
        public async Task<string> ProcessPayment(string cfOrderId)
        {
            // Sandbox: simulate payment (POST to Cashfree sandbox payment API)
            // Return status: "PAID", "FAILED", "EXPIRED"
            // Here, you can use sandbox payment simulation
            return "PAID"; // For demo
        }
        public async Task<string> GetPaymentStatus(string orderId)
        {
            var baseUrl = _settings.BaseUrl; 
            var endpoint = "orders/"+ orderId + "";
            var fullUrl = new Uri(new Uri(baseUrl), endpoint);

            var response = await _client.GetAsync(fullUrl);
                response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var document = JsonDocument.Parse(json);

            // Cashfree returns order_status
            var status = document.RootElement
                                 .GetProperty("order_status")
                                 .GetString();

            return status;
        }


    }
}
