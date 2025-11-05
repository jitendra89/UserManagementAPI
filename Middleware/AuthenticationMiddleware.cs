using System.Net;
using System.Text.Json;
using UserManagementAPI.Models;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public AuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                await HandleUnauthorizedAsync(context, "Authorization header is missing");
                return;
            }

            var token = authHeader.ToString().Replace("Bearer ", string.Empty);

            if (string.IsNullOrEmpty(token))
            {
                await HandleUnauthorizedAsync(context, "Token is missing");
                return;
            }

            // For demo purposes, we're using a simple token validation
            // In production, you should use proper JWT validation
            if (token != _configuration["ApiKey"])
            {
                await HandleUnauthorizedAsync(context, "Invalid token");
                return;
            }

            await _next(context);
        }

        private static async Task HandleUnauthorizedAsync(HttpContext context, string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

            var response = new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.Unauthorized,
                Error = "Unauthorized",
                Details = message
            };

            var result = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(result);
        }
    }
}