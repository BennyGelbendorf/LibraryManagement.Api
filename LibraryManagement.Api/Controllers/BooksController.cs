using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Books;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.RequestParameters;
using LibraryManagement.Api.RequestParameters.Enums;
using LibraryManagement.Api.Services.Contracts;


namespace LibraryManagement.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class BooksController(
    LibraryDbContext dbContext,
    BookMappers bookMappers,
    IBooksService booksService) : WebApiController
{
    private readonly LibraryDbContext _dbContext;
    private readonly BookMappers _bookMappers;



    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _dbContext.Books
            .Include(b => b.Category) // Include the Category navigation property
            .Include(b => b.Authors) // Include the Authors navigation property
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (book == null)
        {
            return Problem(
                detail: $"Book with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var readDto = _bookMappers.ToReadDto(book);
        return Ok(readDto);
    }




    [HttpGet]
    [ProducesResponseType(typeof(List<ReadBookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadBookDto>>> GetAll(CancellationToken cancellationToken,
        [FromQuery] PaginationParameters paginationParams,
        [FromQuery] BookFilteringParameters filteringParams,
        [FromQuery] SortingParameters<BookSortBy> sortingParams)
    {
        var result = await booksService.GetAllAsync(
            cancellationToken,
            paginationParams,
            filteringParams,
            sortingParams);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        Response.Headers.Append("X-Total-Count", result.Value.TotalCount.ToString());
        Response.Headers.Append("X-Total-Pages", result.Value.TotalPages.ToString());

        return Ok(result.Value.Items);


    }




    [HttpPost]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadBookDto>> Create(CreateBookDto createDto, CancellationToken cancellationToken)
    {
        var result = await booksService.CreateAsync(createDto, cancellationToken);
        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        var readDto = result.Value;
        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReadBookDto>> Update(int id, UpdateBookDto updatedBook, CancellationToken cancellationToken)
    {
        var book = await _dbContext.Books
            .Include(b => b.Authors) // Include the Category navigation property
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (book == null)
        {
            return Problem(
                detail: $"Book with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == updatedBook.CategoryId, cancellationToken);
        if (category == null)
        {
            return Problem(
                detail: $"Category with ID {updatedBook.CategoryId} not found.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var uniqueAuthorIds = updatedBook.AuthorIds.Distinct().ToList();

        var authors = await _dbContext.Authors
            .Where(a => uniqueAuthorIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        if (authors.Count != uniqueAuthorIds.Count)
        {
            return Problem(
                detail: "One or more authors with the specified IDs not found.",
                statusCode: StatusCodes.Status400BadRequest);
        }



        if (await _dbContext.Books.AnyAsync(existingBook =>
            existingBook.Id != id &&
            existingBook.Title == updatedBook.Title, cancellationToken))
        {
            return Problem(
                detail: $"A book named {updatedBook.Title} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        UpdateAvailableCopies(updatedBook, book);

        _bookMappers.UpdateEntity(updatedBook, book);
        book.Category = category; // Update the category
        book.Authors = authors; // Update the authors

        await _dbContext.SaveChangesAsync(cancellationToken);

        var readDto = _bookMappers.ToReadDto(book);

        return Ok(readDto);

        static void UpdateAvailableCopies(UpdateBookDto updatedBook, Book book)
        {
            var oldTotalCopies = book.TotalCopies;
            var newTotalCopies = updatedBook.TotalCopies;
            var TotalCopiesDelta = newTotalCopies - oldTotalCopies;

            if (TotalCopiesDelta > 0)
            {
                book.AvailableCopies += TotalCopiesDelta;
            }
            else if (TotalCopiesDelta < 0)
            {
                // need to add loans behavio later to handle this case, for now we will just update the available copies
                book.AvailableCopies += TotalCopiesDelta;
            }
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var bookToBeDeleted = await _dbContext.Books.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (bookToBeDeleted == null)
        {
            return Problem(
                detail: $"Book with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        _dbContext.Books.Remove(bookToBeDeleted);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
