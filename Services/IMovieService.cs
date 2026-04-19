using Movies.Common;
using Movies.DTOs;

namespace Movies.Services
{
    public interface IMovieService
    {
        Task<MovieDto> CreateMovieAsync(CreateMovieDto command);
        Task<MovieDto> GetMovieByIdAsync(Guid id);

        //Task<IEnumerable<MovieDto>> GetAllMoviesAsync();
        Task<PagedResponse<MovieDto>> GetAllMoviesAsync(MovieQueryFilter filter, CancellationToken cancellationToken = default);

        Task UpdateMovieAsync(Guid id, UpdateMovieDto command);
        Task DeleteMovieAsync(Guid id);
    }
}
