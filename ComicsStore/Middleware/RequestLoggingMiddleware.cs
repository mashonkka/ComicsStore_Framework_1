namespace ComicsStore.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString();

        context.Items["RequestId"] = requestId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Request-Id"] = requestId;
            return Task.CompletedTask;
        });

        _logger.LogInformation(
            "Входящий запрос [{RequestId}]:\n\tMethod : {Method}\n\tPath   : {Path}\n\tQuery  : {Query}",
            requestId,
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString);

        if (context.Request.Method is "POST" or "PUT" or "PATCH")
        {
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;
            _logger.LogInformation(
                "Тело запроса [{RequestId}]:\n\t{Body}",
                requestId,
                body.Length > 1000 ? body[..1000] + "..." : body);
        }

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();
            responseBody.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation(
                "Исходящий ответ [{RequestId}]:\n\tStatus : {StatusCode}\n\tBody   : {Body}",
                requestId,
                context.Response.StatusCode,
                responseText.Length > 500 ? responseText[..500] + "..." : responseText);

            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}
