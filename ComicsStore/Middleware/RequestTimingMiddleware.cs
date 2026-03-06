using System.Diagnostics;

namespace ComicsStore.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.Items["RequestId"]?.ToString() ?? "N/A";

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            if (!context.Response.HasStarted)
            {
                context.Response.Headers["X-Execution-Time"] = $"{elapsedMs}ms";
            }

            _logger.LogInformation(
                "Время выполнения [{RequestId}]:\n\tСтатус  : {StatusCode}\n\tЗатрачено: {ElapsedMs} мс",
                requestId,
                context.Response.StatusCode,
                elapsedMs);
        }
    }
}
