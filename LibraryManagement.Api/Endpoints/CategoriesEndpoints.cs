using System;
using FluentValidation;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Mapping;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Api.Extensions;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.RequestParameters;
namespace LibraryManagement.Api.Endpoints;



public static class CategoriesEndpoints
{


    public static void MapCategoriesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");
            //.WithOpenApi();
            
        group.MapGet("/", GetAll);
        group.MapGet("/{id:int}", GetByID)
            .WithName("GetCategoryById")
            .Produces(StatusCodes.Status404NotFound);
        //.Produces<Category>(StatusCodes.Status200OK)
        //.Produces(StatusCodes.Status404NotFound); 

        group.MapGet("/{id:int}/books", GetBooksByCategory)
            //.Produces<List<ReadBookDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
            .AddEndpointFilter<ValidationFilter<CreateCategoryDto>>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);

        group.MapPut("/{id:int}", Update)
            .AddEndpointFilter<ValidationFilter<UpdateCategoryDto>>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);
        
        group.MapDelete("/{id:int}", Delete)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);
    }

    
    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetByID(
        int id,
        LibraryDbContext dbContext,
        CategoryMappers categoryMappers)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
        {
            return TypedResults.Problem(
                detail: $"Category with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }
    
        return TypedResults.Ok(categoryMappers.ToReadDto(category));
    }

    private static async Task<Ok<List<ReadCategoryDto>>> GetAll(
        LibraryDbContext dbContext,
        CategoryMappers categoryMappers)
    {
        var categories = await dbContext.Categories.ToListAsync();
        var readDtos = categories.Select(category => categoryMappers.ToReadDto(category)).ToList();
        return TypedResults.Ok(readDtos);
    }

    private static async Task<Results<Ok<List<ReadBookDto>>, ProblemHttpResult>> GetBooksByCategory(
        int id,
        LibraryDbContext dbContext,
        HttpContext httpContext,
        BookMappers bookMappers,
        int pageNumber = PaginationParameters.DefaultPageNumber,
        int pageSize = PaginationParameters.DefaultPageSize)
    {
        var paginationParams = new PaginationParameters
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };


        var category = await dbContext.Categories.FindAsync(id);
        if (category == null)
        {
            return TypedResults.Problem(
                detail: $"Category with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var query = dbContext.Books
            .Include(b => b.Authors) // Include the Authors navigation property
            .Include(b => b.Category) // Include the Category navigation property
            .Where(b => b.CategoryId == id)
            .AsQueryable();

        var totalBooksCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalBooksCount / paginationParams.PageSize);

        var books = await query
            .OrderBy(b => b.Id)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync();

        var readDtos = books.Select(book => bookMappers.ToReadDto(book)).ToList();

        httpContext.Response.Headers.Add("X-Total-Count", totalBooksCount.ToString());
        httpContext.Response.Headers.Add("X-Total-Pages", totalPages.ToString());
        return TypedResults.Ok(readDtos);
    }

    private static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>> Create(
        CreateCategoryDto createDto,
        LibraryDbContext dbContext,
        CategoryMappers categoryMappers)
    {

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == createDto.Name))
        {
                return TypedResults.Problem(
                detail: $"A category with Name {createDto.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }   

        var category = categoryMappers.ToEntity(createDto);
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();

        var readDto = categoryMappers.ToReadDto(category);
        return TypedResults.CreatedAtRoute(readDto, "GetCategoryById", new { id = category.Id });
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> Update(
        int id,
        UpdateCategoryDto updatedCategory,
        LibraryDbContext dbContext,
        CategoryMappers categoryMappers)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
        {
            return TypedResults.Problem(
                detail: $"Category with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == updatedCategory.Name && existingCategory.Id != id))
        {
            return TypedResults.Problem(
                detail: $"A category with Name {updatedCategory.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        categoryMappers.UpdateEntity(updatedCategory, category);
        await dbContext.SaveChangesAsync();
        var readDto = categoryMappers.ToReadDto(category);
        return TypedResults.Ok(readDto);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(int id, LibraryDbContext dbContext)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return TypedResults.Problem(
                detail: $"Category with ID {id} not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var hasAssociatedBooks = await dbContext.Books.AnyAsync(b => b.CategoryId == id);
        if (hasAssociatedBooks)
        {
            return TypedResults.Problem(
                detail: $"Cannot delete category with ID {id} because it has associated books.",
                statusCode: StatusCodes.Status409Conflict);
        }


        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();
        return TypedResults.NoContent();
    }
    
}
