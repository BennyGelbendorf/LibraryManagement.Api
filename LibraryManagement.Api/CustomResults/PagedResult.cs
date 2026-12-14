using System;
using LibraryManagement.Api.RequestParameters;

namespace LibraryManagement.Api.CustomResults;

public record PagedResult<T> (
    List<T> Items,
    int TotalCount,
    PaginationParameters paginationParameters)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / paginationParameters.PageSize);

}
