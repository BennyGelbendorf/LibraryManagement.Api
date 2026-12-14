using LibraryManagement.Api.Entities;
using Riok.Mapperly.Abstractions;
using LibraryManagement.Api.DTOs.Books;

namespace LibraryManagement.Api.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BookMappers
{
    public partial ReadBookDto ToReadDto(Book source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial Book ToEntity(CreateBookDto source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial void UpdateEntity(UpdateBookDto source, Book target);

}