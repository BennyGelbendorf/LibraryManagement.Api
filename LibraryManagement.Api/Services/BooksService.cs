using System;
using LibraryManagement.Api.CustomResults;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.RequestParameters;
using LibraryManagement.Api.RequestParameters.Enums;
using LibraryManagement.Api.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Errors;
using ErrorOr;

namespace LibraryManagement.Api.Services;

public class BooksService(
    LibraryDbContext dbContext,
    BookMappers bookMappers) : IBooksService
{
    public async Task<ErrorOr<ReadBookDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var book = await dbContext.Books
            .Include(book => book.Category)
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Id == id, cancellationToken);

        if (book is null)
        {
            return BookErrors.BookNotFound(id);
        }

        return bookMappers.ToReadDto(book);
    }

    public async Task<ErrorOr<PagedResult<ReadBookDto>>> GetAllAsync(CancellationToken cancellationToken,
        PaginationParameters paginationParams,
        BookFilteringParameters filteringParams,
        SortingParameters<BookSortBy> sortingParams)
    {

        
        var query = dbContext.Books
            .Include(book => book.Category) // Include the Category navigation property
            .Include(book => book.Authors) // Include the Authors navigation property
            .AsQueryable();
        
        if (filteringParams.Title != null)
        {
            query = query.Where(book => book.Title.Contains(filteringParams.Title));
        }

        if (filteringParams.CategoryId.HasValue)
        {
            query = query.Where(book => book.CategoryId == filteringParams.CategoryId.Value);
        }

        if (filteringParams.AuthorId.HasValue)
        {
            query = query.Where(book => book.Authors.Any(author => author.Id == filteringParams.AuthorId.Value));
        }

        query = sortingParams.SortBy switch
        {
            BookSortBy.Title => sortingParams.SortDirection == SortDirection.Ascending ?
                query.OrderBy(book => book.Title) :
                query.OrderByDescending(book => book.Title),
            BookSortBy.AvailableCopies => sortingParams.SortDirection == SortDirection.Ascending ?
                query.OrderBy(book => book.AvailableCopies) :
                query.OrderByDescending(book => book.AvailableCopies),
            _ => query.OrderBy(book => book.Title) // Default sorting by Title if no valid sort parameter is provided
        };

        var totalBooksCount = await query.CountAsync(cancellationToken);

        var books = await query
            .Include(book => book.Category) // Include the Category navigation property
            .Include(book => book.Authors) // Include the Authors navigation property
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize) // Skip the appropriate number of records based on the page number and page size
            .Take(paginationParams.PageSize) 
            .ToListAsync(cancellationToken);
        var readDtos = books.Select(book => bookMappers.ToReadDto(book)).ToList();

        return new PagedResult<ReadBookDto>(
            readDtos,
            totalBooksCount,
            paginationParams);
    }

    public async Task<ErrorOr<ReadBookDto>> CreateAsync(CreateBookDto bookDto, CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == bookDto.CategoryId, cancellationToken);
        if (category == null)
        {
            return BookErrors.CategoryNotFound(bookDto.CategoryId);
        }

        var uniqueAuthorIds = bookDto.AuthorIds.Distinct().ToList();

        var authors = await dbContext.Authors
            .Where(a => uniqueAuthorIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        if (authors.Count != uniqueAuthorIds.Count)
        {
            return BookErrors.AuthorNotFound();
        }

        var book = bookMappers.ToEntity(bookDto);
        book.AvailableCopies = bookDto.TotalCopies;
        book.Category = category;
        book.Authors = authors;

        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync(cancellationToken);

        return bookMappers.ToReadDto(book);
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var bookToBeDeleted = await dbContext.Books.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (bookToBeDeleted == null)
        {
            return BookErrors.BookNotFound(id);
        }

        dbContext.Books.Remove(bookToBeDeleted);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Deleted;
    }

    public async Task<ErrorOr<ReadBookDto>> UpdateAsync(int id, UpdateBookDto updatedBook, CancellationToken cancellationToken)
    {
        var book = await dbContext.Books
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Id == id, cancellationToken);
        if (book is null)
        {
            return BookErrors.BookNotFound(id);
        }

        var category = await dbContext.Categories
            .FirstOrDefaultAsync(category => category.Id == updatedBook.CategoryId, cancellationToken);
        if (category is null)
        {
            return BookErrors.CategoryNotFound(updatedBook.CategoryId);
        }

        var uniqueAuthorIds = updatedBook.AuthorIds.Distinct().ToList();
        var authors = await dbContext.Authors
            .Where(author => uniqueAuthorIds.Contains(author.Id))
            .ToListAsync(cancellationToken);
        if (authors.Count != uniqueAuthorIds.Count)
        {
            return BookErrors.AuthorNotFound();
        }

        if (await dbContext.Books.AnyAsync(existingBook =>
                existingBook.Id != id &&
                existingBook.Title == updatedBook.Title,
                cancellationToken))
        {
            return BookErrors.BookAlreadyExists(updatedBook.Title);
        }

        UpdateAvailableCopies(updatedBook, book);

        bookMappers.UpdateEntity(updatedBook, book);
        book.Category = category;
        book.Authors = authors;

        await dbContext.SaveChangesAsync(cancellationToken);

        return bookMappers.ToReadDto(book);
    }

    private static void UpdateAvailableCopies(UpdateBookDto updatedBook, Book book)
    {
        book.AvailableCopies += updatedBook.TotalCopies - book.TotalCopies;
    }
}
