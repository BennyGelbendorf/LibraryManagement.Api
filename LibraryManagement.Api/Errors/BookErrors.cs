using System;
using ErrorOr;

namespace LibraryManagement.Api.Errors;

public static class BookErrors
{
    public static Error BookNotFound(int bookId) =>
        Error.NotFound(
            description: $"Book with ID {bookId} not found."
        );

    public static Error CategoryNotFound(int categoryId) => 
        Error.Validation(
            description: $"Category with ID {categoryId} not found."
        );
    public static Error AuthorNotFound() => 
        Error.Validation(
            description: $"One or more authors with the specified IDs not found."
        );

    public static Error BookAlreadyExists(string title) =>
        Error.Conflict(
            description: $"A book named {title} already exists."
        );
}
