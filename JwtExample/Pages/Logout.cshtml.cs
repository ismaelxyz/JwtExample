using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;

namespace JwtExample.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Try to sign out of any authentication schemes and remove the AuthToken cookie.
            try
            {
                // Sign out any registered authentication handlers (safely ignore if none)
                HttpContext.SignOutAsync().GetAwaiter().GetResult();
            }
            catch { /* ignore if no schemes registered */ }

            if (Request.Cookies.ContainsKey("AuthToken"))
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(-1)
                };
                // Overwrite the cookie to effectively remove it on the client
                Response.Cookies.Append("AuthToken", string.Empty, cookieOptions);
            }

            return RedirectToPage("Index");
        }
    }
}
