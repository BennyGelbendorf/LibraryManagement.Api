using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagement.Api.Filters;

public class LogActionFilter : IActionFilter
{
    private readonly ILogger<LogActionFilter> _logger;
    public LogActionFilter(ILogger<LogActionFilter> logger)
    {
        _logger = logger;
    }
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        var httpMethod = context.HttpContext.Request.Method;
        var requestPath = context.HttpContext.Request.Path;

        _logger.LogInformation("Executing action: {ActionName}, HTTP Method: {HttpMethod}, Request Path: {RequestPath}",
            actionName, httpMethod, requestPath);
        
        foreach (var argument in context.ActionArguments)
        {
            _logger.LogInformation("Argument: {ArgumentName}, Value: {@ArgumentValue}",
                argument.Key, argument.Value);
        }
        
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        var StatusCode = context.HttpContext.Response.StatusCode;

        _logger.LogInformation("Executed action: {ActionName}, Status Code: {StatusCode}",
            actionName, StatusCode);
    }
}
