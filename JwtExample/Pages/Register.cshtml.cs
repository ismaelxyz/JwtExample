using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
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

            [System.ComponentModel.DataAnnotations.Required]
            [System.ComponentModel.DataAnnotations.EmailAddress]
            [System.ComponentModel.DataAnnotations.StringLength(200)]
            public string Email { get; set; } = string.Empty;

            [System.ComponentModel.DataAnnotations.Required]
            [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 8, ErrorMessage = "The {0} must be at least {2} characters long.")]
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

            // check if email already exists
            var existing = await _db.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (existing != null)
            {
                ModelState.AddModelError(string.Empty, "An account with that email already exists.");
                TempData["ToastMessage"] = "An account with that email already exists.";
                TempData["ToastType"] = "error";
                return Page();
            }

            // hash the password using PBKDF2
            var passwordHash = HashPassword(Input.Password);

            var user = new User
            {
                Alias = Input.Alias,
                Age = Input.Age,
                FullName = Input.FullName,
                Email = Input.Email,
                PasswordHash = passwordHash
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

            // sign in the newly registered user
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Alias),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email)
            };

            // include avatar path if user uploaded one
            if (!string.IsNullOrEmpty(user.AvatarPath))
            {
                claims.Add(new System.Security.Claims.Claim("avatar", user.AvatarPath));
            }

            // create JWT and set as HttpOnly cookie
            var token = CreateJwtToken(user);
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(int.Parse(HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("JwtSettings").GetValue<string>("ExpiresMinutes") ?? "60"))
            };
            Response.Cookies.Append("AuthToken", token, cookieOptions);

            // success toast
            TempData["ToastMessage"] = "Registration successful. You can now log in.";
            TempData["ToastType"] = "success";

            return RedirectToPage("Index");
        }

        private static string HashPassword(string password)
        {
            // PBKDF2 with HMACSHA256
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            byte[] salt = new byte[16];
            rng.GetBytes(salt);

            using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, 100_000, System.Security.Cryptography.HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            // store as: iterations.salt.base64.hash.base64
            return $"100000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private string CreateJwtToken(Models.User user)
        {
            var config = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("JwtSettings");
            var issuer = config.GetValue<string>("Issuer");
            var audience = config.GetValue<string>("Audience");
            var secret = config.GetValue<string>("Secret");
            var expiresMinutes = config.GetValue<int>("ExpiresMinutes");

            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Alias),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email)
            };

            if (string.IsNullOrEmpty(secret)) throw new InvalidOperationException("JwtSettings:Secret is not configured.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddMinutes(expiresMinutes), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
