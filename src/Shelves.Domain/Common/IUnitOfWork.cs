namespace Shelves.Domain.Common;

public interface IUnitOfWork
{
    bool IsInTransaction { get; }
    Task StartTransactionAsync();
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
    Task CommitTransactionAsync();
    Task RollBackTransactionAsync();
}
