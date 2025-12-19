using Microsoft.Extensions.Configuration;

namespace PaymentgateWayMicroservice.Middleware
{
    public class ApiKeyMiddleware
    {
        public readonly IConfiguration _Config;
        public readonly RequestDelegate _Nexts;

        public ApiKeyMiddleware(IConfiguration Config, RequestDelegate Next) {
            _Config = Config;
            _Nexts = Next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            string Apiky = context.Request.Headers["ApiKey"].ToString();
            if (IsValidApiKey(Apiky))
            {
                await _Nexts(context);
            }
            else {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                var responsejson = new
                {
                    error = "Unauthorized"
                };
                await context.Response.WriteAsJsonAsync(responsejson);
            }
        }

        public bool IsValidApiKey(string ApiKey)
        {
            if (ApiKey == _Config["ApiKey"].ToString())
            {
                return true;
            }
            else {
                return false;
            }
        }
    }
}
