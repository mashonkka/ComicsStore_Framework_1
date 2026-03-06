using System.Text.Json;
using ComicsStore.Exceptions;
using ComicsStore.Models;

namespace ComicsStore.Middleware;

public class ErrorHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var requestId = context.Items["RequestId"]?.ToString() ?? Guid.NewGuid().ToString();

        ErrorResponse response;
        int statusCode;

        switch (exception)
        {
            case Exceptions.NotFoundException notFound:
                statusCode = StatusCodes.Status404NotFound;
                response = new ErrorResponse
                {
                    Code      = "NOT_FOUND",
                    Message   = notFound.Message,
                    RequestId = requestId
                };
                _logger.LogWarning(
                    "Ресурс не найден [{RequestId}]:\n\t{Message}",
                    requestId, notFound.Message);
                break;

            case Exceptions.ValidationException validation:
                statusCode = StatusCodes.Status400BadRequest;
                response = new ErrorResponse
                {
                    Code      = "VALIDATION_ERROR",
                    Message   = validation.Message,
                    RequestId = requestId,
                    Details   = validation.Errors.Count > 0 ? validation.Errors : null
                };
                _logger.LogWarning(
                    "Ошибка валидации [{RequestId}]:\n\tПолей с ошибками: {Count}\n\t{Message}",
                    requestId, validation.Errors.Count, validation.Message);
                break;

            case InvalidOperationException conflict:
                statusCode = StatusCodes.Status409Conflict;
                response = new ErrorResponse
                {
                    Code      = "CONFLICT",
                    Message   = conflict.Message,
                    RequestId = requestId
                };
                _logger.LogWarning(
                    "Конфликт [{RequestId}]:\n\t{Message}",
                    requestId, conflict.Message);
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                response = new ErrorResponse
                {
                    Code      = "INTERNAL_ERROR",
                    Message   = "Внутренняя ошибка сервера. Пожалуйста, попробуйте позже.",
                    RequestId = requestId
                };
                _logger.LogError(exception,
                    "Необработанное исключение [{RequestId}]:\n\t{Type}: {Message}",
                    requestId, exception.GetType().Name, exception.Message);
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}
