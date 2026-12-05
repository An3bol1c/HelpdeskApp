using HelpdeskApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskApp.Filters;

public class PageViewFilter : IAsyncResultFilter
{
    private readonly ApplicationDbContext _db;

    public PageViewFilter(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task OnResultExecutionAsync(
        ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        var request = context.HttpContext.Request;

        var shouldCount =
            request.Cookies["CookieConsent"] == "all" &&
            HttpMethods.IsGet(request.Method) &&
            context.Result is ViewResult;

        var result = await next();

        if (!shouldCount || result.Exception != null ||
            result.Canceled ||
            context.HttpContext.Response.StatusCode != 200)
        {
            return;
        }

        var controller = context.RouteData.Values["controller"];
        var action = context.RouteData.Values["action"];
        var page = $"{controller}/{action}";

        await _db.Database.ExecuteSqlInterpolatedAsync($@"
            INSERT INTO PageViews (Page, Count)
            VALUES ({page}, 1)
            ON CONFLICT(Page)
            DO UPDATE SET Count = Count + 1");
    }
}