using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;
using MvcMovie.Models;

namespace MvcMovie.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MvcMovieContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<MvcMovieContext>>()))
            {
                if (context.Movie.Any())
                {
                    return; // DB has been seeded
                }

                context.Movie.AddRange(
                    new Movie { Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989-2-12"), Genre = "Romantic Comedy", Rating = "R", Price = 7.99M },
                    new Movie { Title = "Ghostbusters", ReleaseDate = DateTime.Parse("1984-3-13"), Genre = "Comedy", Rating = "R", Price = 8.99M },
                    new Movie { Title = "Ghostbusters 2", ReleaseDate = DateTime.Parse("1986-2-23"), Genre = "Comedy", Rating = "R", Price = 9.99M },
                    new Movie { Title = "Rio Bravo", ReleaseDate = DateTime.Parse("1959-4-15"), Genre = "Western", Rating = "R", Price = 3.99M },
                    //3 new to the seed data list
                    new Movie { Title = "Back to the Future", ReleaseDate = DateTime.Parse("1985-7-3"), Genre = "Science Fiction", Rating = "PG", Price = 10.99M },
                    new Movie { Title = "Jurassic Park", ReleaseDate = DateTime.Parse("1993-6-11"), Genre = "Adventure", Rating = "PG-13", Price = 12.99M },
                    new Movie { Title = "The Shawshank Redemption", ReleaseDate = DateTime.Parse("1994-9-23"), Genre = "Drama", Rating = "R", Price = 11.99M }
                );

                context.SaveChanges();
            }
        }
    }
}