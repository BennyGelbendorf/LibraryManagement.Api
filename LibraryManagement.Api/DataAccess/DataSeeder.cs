using System;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Entities;



namespace LibraryManagement.Api.DataAccess;

public static class DataSeeder
{

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        if (!await dbContext.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Fiction" },
                new Category { Name = "Non-Fiction" },
                new Category { Name = "Science" },
                new Category { Name = "History" }
            };

            await dbContext.Categories.AddRangeAsync(categories);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Authors.AnyAsync())
        {
            var authors = new List<Author>
            {
                new Author { FirstName = "John", LastName = "Doe" , YearOfBirth = 1980},
                new Author { FirstName = "Jane", LastName = "Smith", YearOfBirth = 1975 },
                new Author { FirstName = "Albert", LastName = "Einstein", YearOfBirth = 1879 },
                new Author { FirstName = "Isaac", LastName = "Newton", YearOfBirth = 1643 }
            };

            await dbContext.Authors.AddRangeAsync(authors);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Books.AnyAsync())
        {
            var books = new List<Book>
            {
                new Book { Title = "The Great Gatsby", AvailableCopies = 5, TotalCopies = 10, CategoryId = 1 },
                new Book { Title = "To Kill a Mockingbird", AvailableCopies = 3, TotalCopies = 8, CategoryId = 1 },
                new Book { Title = "A Brief History of Time", AvailableCopies = 2, TotalCopies = 5, CategoryId = 3 },
                new Book { Title = "The Communist Manifesto", AvailableCopies = 1, TotalCopies = 3, CategoryId = 2 }
            };

            await dbContext.Books.AddRangeAsync(books);
            await dbContext.SaveChangesAsync();
        }
    }
}

