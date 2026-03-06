using System.Collections.Concurrent;
using ComicsStore.Models;

namespace ComicsStore.Services;

public class ComicRepository : IComicRepository
{
    private readonly ConcurrentDictionary<Guid, Comic> _comics = new();

    public Task<List<Comic>> GetAllAsync()
        => Task.FromResult(_comics.Values.ToList());

    public Task<Comic?> GetByIdAsync(Guid id)
    {
        _comics.TryGetValue(id, out var comic);
        return Task.FromResult(comic);
    }

    public Task<Comic> CreateAsync(Comic comic)
    {
        comic.Id = Guid.NewGuid();
        _comics[comic.Id] = comic;
        return Task.FromResult(comic);
    }
}
