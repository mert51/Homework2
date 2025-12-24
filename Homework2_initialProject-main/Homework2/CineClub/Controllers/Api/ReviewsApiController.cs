using CineClub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CineClub.Controllers.Api;

[ApiController]
[Route("api/reviews")]
public class ReviewsApiController : ControllerBase
{
    private readonly CineDbContext _context;

    public ReviewsApiController(CineDbContext context)
    {
        _context = context;
    }


    // GET: /api/reviews
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reviews = await _context.Reviews
            .OrderBy(r => r.Id)
            .Select(r => new
            {
                id = r.Id,
                content = r.Content,
                rating = r.Rating,
                createdAtUtc = r.CreatedAtUtc.HasValue ? r.CreatedAtUtc.Value.ToString("dd.MM.yyyy HH:mm") : null,
                authorUsername = r.AuthorUsername,
                movieId = r.MovieId
            })
            .ToListAsync();

        return Ok(reviews); // JSON list
    }

    // GET: /api/reviews/{movieId}
    [HttpGet("{movieId:int}")]
    public async Task<IActionResult> GetByMovieId(int movieId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .OrderBy(r => r.Id)
            .Select(r => new
            {
                id = r.Id,
                content = r.Content,
                rating = r.Rating,
                createdAtUtc = r.CreatedAtUtc.HasValue ? r.CreatedAtUtc.Value.ToString("dd.MM.yyyy HH:mm") : null,
                authorUsername = r.AuthorUsername,
                movieId = r.MovieId
            })
            .ToListAsync();

        return Ok(reviews); // JSON list
    }



}







