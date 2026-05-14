using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        if (context.Movie.Any())
        {
            return;   // DB has been seeded
        }

        context.Movie.AddRange(
            // Original tutorial movies
            new Movie
            {
                Title = "When Harry Met Sally",
                ReleaseDate = DateTime.Parse("1989-1-11"),
                Genre = "Romantic Comedy",
                Rating = "R",
                Price = 7.99M
            },
            new Movie
            {
                Title = "Ghostbusters",
                ReleaseDate = DateTime.Parse("1984-3-13"),
                Genre = "Comedy",
                Rating = "PG",
                Price = 8.99M
            },
            new Movie
            {
                Title = "Ghostbusters Two",
                ReleaseDate = DateTime.Parse("1989-6-16"),
                Genre = "Comedy",
                Rating = "PG",
                Price = 9.99M
            },
            new Movie
            {
                Title = "Rio Bravo",
                ReleaseDate = DateTime.Parse("1959-4-15"),
                Genre = "Western",
                Rating = "NR",
                Price = 3.99M
            },
            // Zimondi's favorite movies
            new Movie
            {
                Title = "Black Panther",
                ReleaseDate = DateTime.Parse("2018-2-16"),
                Genre = "Action",
                Rating = "PG",
                Price = 12.99M
            },
            new Movie
            {
                Title = "Coming To America",
                ReleaseDate = DateTime.Parse("1988-6-29"),
                Genre = "Comedy",
                Rating = "R",
                Price = 9.99M
            },
            new Movie
            {
                Title = "The Lion King",
                ReleaseDate = DateTime.Parse("1994-6-15"),
                Genre = "Animation",
                Rating = "G",
                Price = 8.99M
            }
        );
        context.SaveChanges();
    }
}