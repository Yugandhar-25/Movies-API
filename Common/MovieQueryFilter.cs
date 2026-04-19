namespace Movies.Common
{
    public class MovieQueryFilter
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? Search { get; init; }
        public string? SortBy { get; init; }
    }
}
