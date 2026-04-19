using Movies.Common;
using Movies.DTOs;
using Movies.Services;

namespace Movies.Endpoints
{
    public static class MovieEndpoints
    {
        public static void MapMovieEndpoints(this IEndpointRouteBuilder routes)
        {
            var movieApi = routes.MapGroup("/api/movies").WithTags("Movies");

            movieApi.MapPost("/", async (IMovieService movieService, CreateMovieDto command) =>
            {
                var createdMovie = await movieService.CreateMovieAsync(command);
                return TypedResults.Created($"/api/movies/{createdMovie.Id}", createdMovie);
            });

            movieApi.MapGet("/{id}", async (IMovieService movieService, Guid id) =>
            {
                var movie = await movieService.GetMovieByIdAsync(id);
                return movie is not null ? TypedResults.Ok(movie) : (IResult)TypedResults.NotFound(
                    new { Message = $"Movie with ID {id} not found."});
            });

            movieApi.MapGet("/", async ([AsParameters] MovieQueryFilter queryFilter, IMovieService movieService, CancellationToken cancellationToken) =>
            {
                var movies = await movieService.GetAllMoviesAsync(queryFilter, cancellationToken);
                return TypedResults.Ok(movies);
            });

            movieApi.MapPut("/{id}", async (IMovieService movieService, Guid id, UpdateMovieDto command) =>
            {
                await movieService.UpdateMovieAsync(id, command);
                return TypedResults.NoContent();
            });

            movieApi.MapDelete("/{id}", async (IMovieService movieService, Guid id) =>
            {
                await movieService.DeleteMovieAsync(id);
                return TypedResults.NoContent();
            });
        }
    }
}
