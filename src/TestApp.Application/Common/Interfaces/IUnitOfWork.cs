namespace TestApp.Application.Common.Interfaces;

// Owns the transaction boundary only. Repository access lives on IRepositoryFactory.
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // Wraps the given operation + SaveChanges in a DB transaction (with EF Core's
    // execution strategy, so it also plays nicely with retry-on-failure providers).
    // Use this whenever a unit of work touches more than one aggregate/table.
    Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> operation, CancellationToken cancellationToken = default);

    Task ExecuteAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
