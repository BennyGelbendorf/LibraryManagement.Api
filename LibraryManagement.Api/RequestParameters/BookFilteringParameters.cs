using System;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.RequestParameters;

public record BookFilteringParameters
{
    [FromQuery(Name = "title")]
    public string? Title { get; init; }

    [FromQuery(Name = "categoryId")]
    public int? CategoryId { get; init; }

    [FromQuery(Name = "authorId")]
    public int? AuthorId { get; init; }
}
