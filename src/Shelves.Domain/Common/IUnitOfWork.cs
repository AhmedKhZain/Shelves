namespace Shelves.Domain.Common;

public interface IUnitOfWork
{
    bool IsInTransaction { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task StartTransactionAsync();

    Task CommitTransactionAsync(
        CancellationToken cancellationToken = default);

    Task RollBackTransactionAsync();
}
