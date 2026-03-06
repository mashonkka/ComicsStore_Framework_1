using ComicsStore.Models;

namespace ComicsStore.Services;

public class ComicService : IComicService
{
    private readonly IComicRepository _repository;

    public ComicService(IComicRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ComicDto>> GetAllAsync()
    {
        var comics = await _repository.GetAllAsync();
        return comics.Select(MapToDto).ToList();
    }

    public async Task<ComicDto?> GetByIdAsync(Guid id)
    {
        var comic = await _repository.GetByIdAsync(id);
        return comic is null ? null : MapToDto(comic);
    }

    public async Task<(bool Success, ComicDto? Comic, string? ErrorMessage)> CreateAsync(CreateComicRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return (false, null, "Название комикса не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.Author))
            return (false, null, "Имя автора не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.Artist))
            return (false, null, "Имя художника не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.Publisher))
            return (false, null, "Название издателя не может быть пустым");

        if (request.Price < 0)
            return (false, null, "Цена не может быть отрицательной");

        if (request.Year < 1800 || request.Year > DateTime.Now.Year + 1)
            return (false, null, $"Год издания должен быть между 1800 и {DateTime.Now.Year + 1}");

        var comic = new Comic
        {
            Title     = request.Title.Trim(),
            Author    = request.Author.Trim(),
            Artist    = request.Artist.Trim(),
            Publisher = request.Publisher.Trim(),
            Year      = request.Year,
            Price     = request.Price
        };

        var created = await _repository.CreateAsync(comic);
        return (true, MapToDto(created), null);
    }

    private static ComicDto MapToDto(Comic c) => new()
    {
        Id        = c.Id,
        Title     = c.Title,
        Author    = c.Author,
        Artist    = c.Artist,
        Publisher = c.Publisher,
        Year      = c.Year,
        Price     = c.Price
    };
}
