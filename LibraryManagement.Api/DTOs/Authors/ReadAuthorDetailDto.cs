using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.DTOs.Authors;
public record ReadAuthorDetailDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required int? YearOfBirth { get; init; }

    public ICollection<AuthorBookDto> Books { get; init; } = [];
}