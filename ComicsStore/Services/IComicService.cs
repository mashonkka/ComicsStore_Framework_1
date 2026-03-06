using ComicsStore.Models;

namespace ComicsStore.Services;

public interface IComicService
{
    Task<List<ComicDto>> GetAllAsync();
    Task<ComicDto?> GetByIdAsync(Guid id);
    Task<(bool Success, ComicDto? Comic, string? ErrorMessage)> CreateAsync(CreateComicRequest request);
}
