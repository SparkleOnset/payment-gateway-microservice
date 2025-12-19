using System.Text;

namespace PaymentgateWayMicroservice.Middleware
{
    public class ExceptionLoggingMiddleware
    {
        public readonly RequestDelegate _next;


        public ExceptionLoggingMiddleware(RequestDelegate next) {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) {
                Logexception(ex, context);
                await HandleExceptionAsync(context, ex);


            }
        
        }

        public void Logexception(Exception ex ,HttpContext context) {

            string LogFolder = "Log" + DateTime.Now.ToString("yyyyMMdd");

            string baseDirectory = Path.Combine(Directory.GetCurrentDirectory(),LogFolder);

            Directory.CreateDirectory(baseDirectory);
            string LogFilePath = Path.Combine(baseDirectory +"Log" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("Exception Message : " + ex?.Message.ToString() + Environment.NewLine);
            stringBuilder.Append("Stack Trace : " + ex?.StackTrace + Environment.NewLine);
            stringBuilder.Append("Path of Api Requested: " + context?.Request.Path.ToString() + Environment.NewLine);
            stringBuilder.Append("Time Stamp: " + DateTime.Now.ToString() + Environment.NewLine);

          
                File.WriteAllText(LogFilePath, stringBuilder.ToString() + Environment.NewLine);
         

        }
        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Set response content type and status code
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            // Create a simple JSON response
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Internal Server Error",
                Detail = ex.Message // optional, remove in production
            };

            var json = System.Text.Json.JsonSerializer.Serialize(response);

            return context.Response.WriteAsync(json);
        }


    }
}
