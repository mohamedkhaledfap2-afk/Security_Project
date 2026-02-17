using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Security_project.Middleware
{
    public class ExceptionHandling
    {
        public ExceptionHandling(RequestDelegate requestDelegate 
            , ILogger<ExceptionHandling> logger)
        {
            _logger = logger;
            _requestDelegate = requestDelegate;
        }
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<ExceptionHandling> _logger;
        public async Task invoketask(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "an handeld exception occured");
                await HandleExceptionAsync(context, ex);
            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var result = System.Text.Json.JsonSerializer.Serialize(new { error = exception.Message });
            return context.Response.WriteAsync(result);
        }
    }
}
