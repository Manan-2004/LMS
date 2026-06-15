using System.Security.Authentication;
using System.Text.Json;

namespace LMS.Common
{
    public class Exceptionmiddleware
    {
        private readonly RequestDelegate _next;
        public Exceptionmiddleware(RequestDelegate next)
        {
            _next = next;
        }
        private async Task HandleExceptionAsync(HttpContext context, int statusCode, string message)
        {
 
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new ApiResponse<string>
            {
                Success = false,
                Message = message,
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, 500, "Internal server error");
            }
        }
    }
}
