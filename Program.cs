
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp28
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new GameDbContext())
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                SeedData(db);


                var newGame = new Game
                {
                    Title = "Cyberpunk 2077",
                    Platform = "PC",
                    ReleaseYear = 2020,
                    Price = 39.99m,
                    PublisherId = db.Publishers.First().Id
                };
                db.Games.Add(newGame);
                db.SaveChanges();
                Console.WriteLine("Game created: " + newGame.Title);

                var games = db.Games
                    .Include(g => g.Genres)
                    .ToList();
                Console.WriteLine("\nAll games with genres:");
                foreach (var g in games)
                    Console.WriteLine($"{g.Title} -> {string.Join(", ", g.Genres.Select(x => x.Name))}");

                var firstGame = db.Games.First();
                firstGame.Price = 49.99m;
                db.SaveChanges();
                Console.WriteLine($"\nUpdated {firstGame.Title}, new price: {firstGame.Price}");

                var gameToDelete = db.Games.First(g => g.Title == "Cyberpunk 2077");
                db.Games.Remove(gameToDelete);
                db.SaveChanges();
                Console.WriteLine("\nDeleted Cyberpunk 2077");

                Console.WriteLine("\n=== CUSTOM METHODS ===");

                var rpg = db.Genres.Include(g => g.Games).First(g => g.Name == "RPG");
                Console.WriteLine("\nRPG games:");
                foreach (var g in rpg.Games)
                    Console.WriteLine(g.Title);

                var skyrim = db.Games.Include(g => g.Genres).First(g => g.Title == "Skyrim");
                Console.WriteLine($"\nGenres of {skyrim.Title}:");
                foreach (var genre in skyrim.Genres)
                    Console.WriteLine(genre.Name);

                var publisher = db.Publishers.First(p => p.Name == "Bethesda");
                db.Entry(publisher).Collection(p => p.Games).Load();
                Console.WriteLine($"\nGames by {publisher.Name}:");
                foreach (var g in publisher.Games)
                    Console.WriteLine(g.Title);

                Console.WriteLine("\n=== Change Tracker ===");
                foreach (var entry in db.ChangeTracker.Entries())
                {
                    Console.WriteLine($"{entry.Entity.GetType().Name} - {entry.State}");
                }
            }
        }

        static void SeedData(GameDbContext db)
        {
            var publisher1 = new Publisher { Name = "Bethesda", Country = "USA", FoundationYear = 1986, Website = "https://bethesda.net" };
            var publisher2 = new Publisher { Name = "Ubisoft", Country = "France", FoundationYear = 1986, Website = "https://ubisoft.com" };

            var genreRpg = new Genre { Name = "RPG", Description = "Role-playing game" };
            var genreAction = new Genre { Name = "Action", Description = "Action games" };

            var game1 = new Game { Title = "Skyrim", Platform = "PC", ReleaseYear = 2011, Price = 19.99m, Publisher = publisher1 };
            game1.Genres.Add(genreRpg);

            var game2 = new Game { Title = "Assassin's Creed", Platform = "PC", ReleaseYear = 2007, Price = 9.99m, Publisher = publisher2 };
            game2.Genres.Add(genreAction);

            db.Publishers.AddRange(publisher1, publisher2);
            db.Genres.AddRange(genreRpg, genreAction);
            db.Games.AddRange(game1, game2);

            db.SaveChanges();
        }
    }
}
