using System;
using LibraryManagement.Api.CustomResults;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.RequestParameters;
using LibraryManagement.Api.RequestParameters.Enums;
using ErrorOr;

namespace LibraryManagement.Api.Services.Contracts;

public interface IBooksService
{
    Task<ErrorOr<ReadBookDto>> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ErrorOr<PagedResult<ReadBookDto>>> GetAllAsync(CancellationToken cancellationToken,
        PaginationParameters paginationParams,
        BookFilteringParameters filteringParams,
        SortingParameters<BookSortBy> sortingParams);

    Task<ErrorOr<ReadBookDto>> CreateAsync(CreateBookDto bookDto, CancellationToken cancellationToken);

    Task<ErrorOr<Deleted>> DeleteAsync(int id, CancellationToken cancellationToken);
    
    Task<ErrorOr<ReadBookDto>> UpdateAsync(int id, UpdateBookDto updatedBook, CancellationToken cancellationToken);
}
