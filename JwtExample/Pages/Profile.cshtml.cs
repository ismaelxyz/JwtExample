using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using JwtExample.Data;
using JwtExample.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtExample.Pages
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProfileModel(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public string AvatarUrl { get; set; } = "/uploads/default-avatar.png";

        public class InputModel
        {
            public string FullName { get; set; } = string.Empty;
            public int Age { get; set; }
            public string Email { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId)) return Forbid();

            var user = await _db.Users.FindAsync(userId);
            if (user == null) return NotFound();

            Input.FullName = user.FullName;
            Input.Age = user.Age;
            Input.Email = user.Email;
            AvatarUrl = string.IsNullOrEmpty(user.AvatarPath) ? "/uploads/default-avatar.png" : "/" + user.AvatarPath;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId)) return Forbid();

            var user = await _db.Users.FindAsync(userId);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            user.FullName = Input.FullName;
            user.Age = Input.Age;
            user.Email = Input.Email;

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

            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            TempData["ToastMessage"] = "Profile updated.";
            TempData["ToastType"] = "success";

            return RedirectToPage();
        }
    }
}
