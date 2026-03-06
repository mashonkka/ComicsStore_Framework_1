using ComicsStore.Models;

namespace ComicsStore.Services;

public interface IComicRepository
{
    Task<List<Comic>> GetAllAsync();
    Task<Comic?> GetByIdAsync(Guid id);
    Task<Comic> CreateAsync(Comic comic);
}
