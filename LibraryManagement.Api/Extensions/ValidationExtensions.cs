using System;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManagement.Api.Extensions;

public static class ValidationExtensions
{
    public static ProblemHttpResult ToProblem(this ValidationResult validationResult)
    {
        return TypedResults.Problem(
            new ValidationProblemDetails(validationResult.ToDictionary())
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = "One or more validation errors occurred."
            });
    }
}
