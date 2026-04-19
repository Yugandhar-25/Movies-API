using Microsoft.EntityFrameworkCore;
using Movies.Common;
using Movies.DTOs;
using Movies.Models;
using Movies.Persistence;

namespace Movies.Services
{
    public class MovieService: IMovieService
    {
        private readonly MovieDbContext _dbContext;
        private readonly ILogger<MovieService> _logger;

        public MovieService(MovieDbContext dbContext, ILogger<MovieService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<MovieDto> CreateMovieAsync(CreateMovieDto command)
        {
            var movie = Movie.Create(command.Title, command.Genre, command.ReleaseDate, command.Rating);
            await _dbContext.Movies.AddAsync(movie);
            await _dbContext.SaveChangesAsync();
            return new MovieDto(movie.Id, movie.Title, movie.Genre, movie.ReleaseDate, movie.Rating);
        }

        public async Task DeleteMovieAsync(Guid id)
        {
            var movie = await _dbContext.Movies.FindAsync(id);
            if(movie is not null)
            {
                _dbContext.Movies.Remove(movie);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<PagedResponse<MovieDto>> GetAllMoviesAsync(MovieQueryFilter filter, CancellationToken cancellationToken = default)
        {
            var pageNumber = Math.Max(1, filter.PageNumber);
            var pageSize = Math.Clamp(filter.PageSize, 1, 50);
            var query = _dbContext.Movies.AsNoTracking().AsQueryable();
            query = query.ApplySearch(filter.Search);

            var totalRecords = await query.CountAsync(cancellationToken);
            query=query.ApplySort(string.IsNullOrWhiteSpace(filter.SortBy) ? "Title" : filter.SortBy);

            var movies = await query.ApplyPagination(pageNumber, pageSize)
                .Select(m => new MovieDto(m.Id, m.Title, m.Genre, m.ReleaseDate, m.Rating))
                .ToListAsync(cancellationToken);
            
            return new PagedResponse<MovieDto>
            {
                data = movies,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                TotalRecords = totalRecords
            };
        }

        public async Task<MovieDto?> GetMovieByIdAsync(Guid id)
        {
            var movie = await _dbContext.Movies.AsNoTracking().FirstOrDefaultAsync(m=>m.Id == id);
            if (movie == null) return null;
            return new MovieDto(movie.Id, movie.Title, movie.Genre, movie.ReleaseDate, movie.Rating);
        }

        public async Task UpdateMovieAsync(Guid id, UpdateMovieDto command)
        {
            var movie = await _dbContext.Movies.FindAsync(id);
            if (movie is null)       
            {
                throw new InvalidOperationException($"Movie with id {id} not found.");
            }
            movie.Update(command.Title, command.Genre, command.ReleaseDate, command.Rating);
            await _dbContext.SaveChangesAsync();
        }
    }
}
