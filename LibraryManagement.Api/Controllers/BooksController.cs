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
    IBooksService booksService) : WebApiController
{

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await booksService.GetByIdAsync(id, cancellationToken);
        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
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
        var result = await booksService.UpdateAsync(id, updatedBook, cancellationToken);
        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await booksService.DeleteAsync(id, cancellationToken);
        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return NoContent();
    }
}
