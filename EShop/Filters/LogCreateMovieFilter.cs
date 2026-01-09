using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;

namespace EShop.Filters;

public class LogCreateMovieFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        Log.Information(
            "CreateMovie request started. Path: {Path}, Method: {Method}, Arguments: {@Arguments}",
            context.HttpContext.Request.Path,
            context.HttpContext.Request.Method,
            context.ActionArguments);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        Log.Information(
            "CreateMovie request finished. StatusCode: {StatusCode}",
            context.HttpContext.Response.StatusCode
        );
    }
}