using System.Collections.Concurrent;
using TestApp.Application.Common.Interfaces;
using TestApp.Infrastructure.Persistence;

namespace TestApp.Infrastructure.Repositories;

public class RepositoryFactory : IRepositoryFactory
{
    private readonly ApplicationDbContext _context;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();

    public RepositoryFactory(ApplicationDbContext context) => _context = context;

    public IRepository<T> Repository<T>() where T : class =>
        (IRepository<T>)_repositories.GetOrAdd(typeof(T), _ => new Repository<T>(_context));
}
