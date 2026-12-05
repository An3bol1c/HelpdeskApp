using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HelpdeskApp.Controllers;

[AllowAnonymous]
public class CookieController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetConsent(string consent, string? returnUrl)
    {
        if (consent != "all" && consent != "necessary")
        {
            return BadRequest();
        }

        Response.Cookies.Append("CookieConsent", consent,
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Path = "/"
            });

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl!);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ResetConsent(string? returnUrl)
    {
        Response.Cookies.Delete("CookieConsent",
            new CookieOptions { Path = "/" });

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl!);
        }

        return RedirectToAction("Index", "Home");
    }
}