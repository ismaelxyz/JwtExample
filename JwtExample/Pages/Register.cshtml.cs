using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using JwtExample.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtExample.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly JwtExample.Data.ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public RegisterModel(JwtExample.Data.ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public class InputModel
        {
            [System.ComponentModel.DataAnnotations.Required]
            [System.ComponentModel.DataAnnotations.StringLength(100)]
            public string Alias { get; set; } = string.Empty;

            [System.ComponentModel.DataAnnotations.Range(0, 150)]
            public int Age { get; set; }

            [System.ComponentModel.DataAnnotations.Required]
            [System.ComponentModel.DataAnnotations.StringLength(200)]
            public string FullName { get; set; } = string.Empty;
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

            var user = new User
            {
                Alias = Input.Alias,
                Age = Input.Age,
                FullName = Input.FullName
            };

            if (AvatarFile != null && AvatarFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AvatarFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                await using var stream = System.IO.File.Create(filePath);
                await AvatarFile.CopyToAsync(stream);
                user.AvatarPath = Path.Combine("uploads", fileName).Replace("\\", "/");
            }

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
