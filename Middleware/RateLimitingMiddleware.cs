
using System.Configuration;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
namespace PaymentgateWayMicroservice.Middleware
{
 
    public class RateLimitingMiddleware
    {

        public RequestDelegate _next;

        Dictionary<string, (int RateCount, DateTime RateTime)> HoldApiKey = new Dictionary<string, (int RateCount, DateTime RateTime)>();

        public readonly IConfiguration _configuration;

        public RateLimitingMiddleware(IConfiguration configuration, RequestDelegate next) {
            _configuration = configuration;
             _next = next;
        }
        public async Task InvokeAsync(HttpContext context) {
            string RequestIpAddress = context.Connection.RemoteIpAddress.ToString();
            string Apiky = context.Request.Headers["ApiKey"].ToString();
            if (IsLimitExceeded(Apiky))
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "application/json";
                var responsejson = new
                {
                    error = "Too Many Request"
                };
                await context.Response.WriteAsJsonAsync(responsejson);
                return;
            }
            else {
                await RecordRequest(Apiky);
                await _next(context);
            }

        }

        public bool IsLimitExceeded(string ApiKey) {
            int RateLimit = Convert.ToInt32(_configuration["RateLimit"]);
            if (HoldApiKey.ContainsKey(ApiKey) && HoldApiKey[ApiKey].RateCount == RateLimit)
            {
                return true;
            }
            return false;
        }

        public async Task RecordRequest(string Apiky) {

            int RateLimit = Convert.ToInt32(_configuration["RateLimit"]);
            int TimeLimit = Convert.ToInt32(_configuration["RateTimeLimit"]);
            var oldHoldApiKey = HoldApiKey.GetValueOrDefault(Apiky);

            if (HoldApiKey.ContainsKey(Apiky) && oldHoldApiKey.RateTime >= DateTime.Now && oldHoldApiKey.RateCount < RateLimit)
            {
                HoldApiKey[Apiky] = (oldHoldApiKey.RateCount + 1, oldHoldApiKey.RateTime);
            }
            else {
                HoldApiKey[Apiky] = (1, DateTime.Now.AddMinutes(TimeLimit));
            }
        }
    }
}
