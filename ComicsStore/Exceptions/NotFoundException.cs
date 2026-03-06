namespace ComicsStore.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string resourceName, object key)
        : base($"Ресурс '{resourceName}' с идентификатором '{key}' не найден.") { }
}
