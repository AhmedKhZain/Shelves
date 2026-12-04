
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Shelves.Domain.Common;

namespace Shelves.Domain.Persistence;

public class ShelvesDbContext : DbContext, IUnitOfWork
{
    private IDbContextTransaction? _dbContextTransaction;

    public ShelvesDbContext(
        DbContextOptions<ShelvesDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;


    // Transaction State
    public bool IsInTransaction =>
        _dbContextTransaction is not null;


    // Start Transaction
    public async Task StartTransactionAsync()
    {
        if (IsInTransaction)
            return;

        _dbContextTransaction =
            await Database.BeginTransactionAsync();
    }


    // Commit Transaction
    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_dbContextTransaction is null)
        {
            throw new InvalidOperationException(
                "No active transaction to commit.");
        }

        try
        {
            await SaveChangesAsync(cancellationToken);

            await _dbContextTransaction.CommitAsync(
                cancellationToken);
        }
        catch
        {
            await RollBackTransactionAsync();
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }


    // Rollback Transaction
    public async Task RollBackTransactionAsync()
    {
        if (_dbContextTransaction is null)
            return;

        try
        {
            await _dbContextTransaction.RollbackAsync();
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }


    // Apply Entity Configurations
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ShelvesDbContext).Assembly);
    }


    // Async Dispose
    public override async ValueTask DisposeAsync()
    {
        await DisposeTransactionAsync();

        await base.DisposeAsync();
    }


    // Sync Dispose
    public override void Dispose()
    {
        _dbContextTransaction?.Dispose();
        _dbContextTransaction = null;

        base.Dispose();
    }


    // Dispose Transaction
    private async Task DisposeTransactionAsync()
    {
        if (_dbContextTransaction is not null)
        {
            await _dbContextTransaction.DisposeAsync();

            _dbContextTransaction = null;
        }
    }
}
