public class RequestTimeMiddleware(RequestDelegate _next ,ILogger<RequestTimeMiddleware> logger)
{
    private readonly RequestDelegate next=_next;
    public async Task InvokeAsync(HttpContext context)
    {
        logger.LogInformation("Request started at:");
        var staRtTime = DateTime.UtcNow;
       await next(context);   
      var endTime = DateTime.UtcNow;
      logger.LogInformation($"Request took {(endTime - staRtTime).TotalMilliseconds} milliseconds");
    }
} 