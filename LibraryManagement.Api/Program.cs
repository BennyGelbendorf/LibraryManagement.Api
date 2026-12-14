using LibraryManagement.Api.Endpoints;
using LibraryManagement.Api.DataAccess;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using LibraryManagement.Api.Mapping;
using FluentValidation;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Validators.Categories;
using LibraryManagement.Api.Middleware;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.Services.Contracts;
using LibraryManagement.Api.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("LibraryDb")));
builder.Services.AddScoped<AuthorMappers>();
builder.Services.AddScoped<BookMappers>();
builder.Services.AddScoped<CategoryMappers>();
builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryDtoValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<LogActionFilter>();
builder.Services.AddScoped<IBooksService, BooksService>();

var app = builder.Build();
app.UseExceptionHandler();
// redirect HTTP requests to HTTPS
app.UseHttpsRedirection();
app.UseMiddleware<RequestTimingMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await DataSeeder.SeedAsync(app.Services);
}


app.MapCategoriesEndpoints();
app.MapControllers();

app.Run();


