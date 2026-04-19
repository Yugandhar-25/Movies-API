namespace Movies.Models
{
    public abstract class EntityBase
    {
        public Guid Id { get; private init; }
        public DateTimeOffset Created { get; private set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset LastModified { get; private set; } = DateTimeOffset.UtcNow;

        public void UpdateLastModified()
        {
            LastModified = DateTimeOffset.UtcNow;
        }
    }
}
