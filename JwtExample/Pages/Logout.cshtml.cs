using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace JwtExample.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (Request.Cookies.ContainsKey("AuthToken"))
            {
                Response.Cookies.Delete("AuthToken");
            }
            return RedirectToPage("Index");
        }
    }
}
