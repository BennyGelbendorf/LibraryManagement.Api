using System;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Entities;

namespace LibraryManagement.Api.DataAccess;

public class LibraryDbContext :DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Book> Books => Set<Book>();
}


