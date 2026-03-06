namespace ComicsStore.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string field, string error)
        : base($"Ошибка валидации поля '{field}': {error}")
    {
        Errors = new Dictionary<string, string[]>
        {
            [field] = [error]
        };
    }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Запрос содержит ошибки валидации.")
    {
        Errors = new Dictionary<string, string[]>(errors);
    }
}
