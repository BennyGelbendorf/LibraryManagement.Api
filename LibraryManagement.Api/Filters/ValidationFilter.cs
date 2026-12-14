using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace LibraryManagement.Api.Filters;

public class ValidationFilter<T> : IEndpointFilter where T : class
{
	public async ValueTask<object?> InvokeAsync(
		EndpointFilterInvocationContext context,
		EndpointFilterDelegate next)
	{
		var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<T>>();
		var Dto = context.Arguments.OfType<T>().FirstOrDefault();
		var validationResult = await validator.ValidateAsync(Dto);
		if (!validationResult.IsValid)
		{
			var errors = validationResult.Errors
				.GroupBy(error => error.PropertyName)
				.ToDictionary(
					group => group.Key,
					group => group.Select(error => error.ErrorMessage).ToArray());
			return Results.ValidationProblem(errors);
		}
		return await next(context);
	}
}
