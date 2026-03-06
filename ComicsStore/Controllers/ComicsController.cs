using Microsoft.AspNetCore.Mvc;
using ComicsStore.Models;
using ComicsStore.Services;

namespace ComicsStore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ComicsController : ControllerBase
{
    private readonly IComicService _comicService;
    private readonly ILogger<ComicsController> _logger;

    public ComicsController(IComicService comicService, ILogger<ComicsController> logger)
    {
        _comicService = comicService;
        _logger = logger;
    }

    // GET: api/comics
    [HttpGet]
    [ProducesResponseType(typeof(List<ComicDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ComicDto>>> GetAll()
    {
        var comics = await _comicService.GetAllAsync();
        return Ok(comics);
    }

    // GET: api/comics/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ComicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComicDto>> GetById(Guid id)
    {
        var comic = await _comicService.GetByIdAsync(id);

        if (comic is null)
        {
            return NotFound(new ErrorResponse
            {
                Code      = "NOT_FOUND",
                Message   = $"Комикс с ID {id} не найден",
                RequestId = RequestId
            });
        }

        return Ok(comic);
    }

    // POST: api/comics
    [HttpPost]
    [ProducesResponseType(typeof(ComicDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ComicDto>> Create([FromBody] CreateComicRequest request)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Неверные данные запроса";

            return BadRequest(new ErrorResponse
            {
                Code      = "VALIDATION_ERROR",
                Message   = firstError,
                RequestId = RequestId
            });
        }

        var result = await _comicService.CreateAsync(request);

        if (!result.Success)
        {
            return BadRequest(new ErrorResponse
            {
                Code      = "VALIDATION_ERROR",
                Message   = result.ErrorMessage!,
                RequestId = RequestId
            });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Comic!.Id }, result.Comic);
    }

    private string RequestId =>
        HttpContext.Items["RequestId"]?.ToString() ?? Guid.NewGuid().ToString();
}
