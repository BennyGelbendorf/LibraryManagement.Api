using System;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Authors;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.RequestParameters;

namespace LibraryManagement.Api.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _dbContext;
    private readonly AuthorMappers _authorMappers;

    public AuthorsController(LibraryDbContext dbContext, AuthorMappers authorMappers)
    {
        _dbContext = dbContext;
        _authorMappers = authorMappers;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadAuthorDetailDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var author = await _dbContext.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        
        if (author == null)
        {
            return Problem(
                detail: $"Author with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var readDto = _authorMappers.ToReadDetailDto(author);
        return Ok(readDto);
    }


    [HttpGet]
    [ProducesResponseType(typeof(List<ReadAuthorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadAuthorDto>>> GetAll(CancellationToken cancellationToken,
        [FromQuery] PaginationParameters paginationParams)
    {
        var authors = await _dbContext.Authors
            .OrderBy(author => author.Id)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);
        var readDtos = authors.Select(author => _authorMappers.ToReadDto(author)).ToList();

        return Ok(readDtos);
    }




    [HttpPost]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadAuthorDto>> Create(CreateAuthorDto createDto, CancellationToken cancellationToken)
    {

        var author = _authorMappers.ToEntity(createDto);

        _dbContext.Authors.Add(author);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var readDto = _authorMappers.ToReadDetailDto(author);

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReadAuthorDto>> Update(int id, UpdateAuthorDto updatedAuthor, CancellationToken cancellationToken)
    {

        var author = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (author == null)
        {
            return Problem(
                detail: $"Author with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (await _dbContext.Authors.AnyAsync(existingAuthor =>
            existingAuthor.Id != id &&
            existingAuthor.FirstName == updatedAuthor.FirstName &&
            existingAuthor.LastName == updatedAuthor.LastName, cancellationToken))
        {
            return Problem(
                detail: $"An author named {updatedAuthor.FirstName} {updatedAuthor.LastName} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        _authorMappers.UpdateEntity(updatedAuthor, author);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var readDto = _authorMappers.ToReadDto(author);

        return Ok(readDto);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var authorToBeDeleted = await _dbContext.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (authorToBeDeleted == null)
        {
            return Problem(
                detail: $"Author with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (authorToBeDeleted.Books.Count != 0)
        {
            return Problem(
                detail: $"Cannot delete author with ID {id} because they have associated books.",
                statusCode: StatusCodes.Status409Conflict);
        }

        _dbContext.Authors.Remove(authorToBeDeleted);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
