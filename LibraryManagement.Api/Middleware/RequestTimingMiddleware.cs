using System;

namespace LibraryManagement.Api.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            context.Response.Headers.Add("X-Response-Time-Ms", $"{stopwatch.ElapsedMilliseconds}ms");
            return Task.CompletedTask;
        });
    
        await _next(context);
    }
}
