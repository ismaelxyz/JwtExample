using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using JwtExample.Data;
using Microsoft.EntityFrameworkCore;

namespace JwtExample.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public LoginModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Alias")]
            public string Alias { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // This example project doesn't store passwords. We'll just check that the alias exists.
            var exists = await _db.Users.AnyAsync(u => u.Alias == Input.Alias);
            if (!exists)
            {
                ModelState.AddModelError(string.Empty, "Invalid alias or password.");
                return Page();
            }

            // TODO: integrate real authentication & JWT issuance. For now redirect to Home.
            return RedirectToPage("Index");
        }
    }
}
