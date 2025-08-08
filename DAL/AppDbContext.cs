using Domain.Database;
using Microsoft.EntityFrameworkCore;
using Player = Domain.Player;

namespace DAL;

// dotnet ef migrations add --project DAL --startup-project ConsoleApp InitialCreate
// dotnet ef migrations remove --project DAL
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games { get; set; } = default!;
    public DbSet<Domain.Database.Player> Players { get; set; } = default!;
}