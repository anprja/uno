using DAL;
using MenuSystem;
using Microsoft.EntityFrameworkCore;

var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite("Data Source=app.db")
    .EnableDetailedErrors()
    .EnableSensitiveDataLogging()
    .Options;
using var db = new AppDbContext(contextOptions);

db.Database.Migrate();

IGameRepository gameRepository = new GameRepositoryEF(db);

RunGameMenu();
return;

void RunGameMenu()
{
    var menu = new MainMenu(gameRepository);
    menu.DrawMainMenu();
}