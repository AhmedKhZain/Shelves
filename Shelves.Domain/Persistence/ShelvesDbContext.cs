using Microsoft.EntityFrameworkCore;

namespace Shelves.Domain.Persistence;

public class ShelvesDbContext : DbContext
{

                            // استقبال الإعدادات والتعامل مع الـ Entities
    public ShelvesDbContext(DbContextOptions<ShelvesDbContext> options) : base(options)
    {
    }

   // ربط الكلاسات بال DBcontext علشان تتعمل لما اعمل migration
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Authr> Authors { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;


    //يدور علي ال configuration  Tableويعملها علي ال
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShelvesDbContext).Assembly);
    }

}
