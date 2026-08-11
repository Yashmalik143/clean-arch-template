namespace TestApp.Application.Common.Interfaces;

// Resolves a generic IRepository<T> for any entity. Kept separate from IUnitOfWork
// so services only depend on what they actually need (a transaction boundary vs.
// entity access), and so IUnitOfWork stays free of generic-type resolution concerns.
public interface IRepositoryFactory
{
    IRepository<T> Repository<T>() where T : class;
}
