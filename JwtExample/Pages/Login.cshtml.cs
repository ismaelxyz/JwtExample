using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using JwtExample.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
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

            var user = await _db.Users.SingleOrDefaultAsync(u => u.Alias == Input.Alias);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid alias or password.");
                return Page();
            }

            if (!VerifyPassword(Input.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid alias or password.");
                return Page();
            }

            var token = CreateJwtToken(user);

            // set token in HttpOnly secure cookie
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(int.Parse(HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("JwtSettings").GetValue<string>("ExpiresMinutes") ?? "60"))
            };
            Response.Cookies.Append("AuthToken", token, cookieOptions);

            return RedirectToPage("Index");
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
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email ?? string.Empty)
            };

            // include avatar path in token claims if present (stored as uploads/<file>)
            if (!string.IsNullOrEmpty(user.AvatarPath))
            {
                claims.Add(new System.Security.Claims.Claim("avatar", user.AvatarPath));
            }

            if (string.IsNullOrEmpty(secret)) throw new InvalidOperationException("JwtSettings:Secret is not configured.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddMinutes(expiresMinutes), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static bool VerifyPassword(string password, string stored)
        {
            // stored format: iterations.salt.base64.hash.base64
            try
            {
                var parts = stored.Split('.', 3);
                if (parts.Length != 3) return false;
                var iterations = int.Parse(parts[0]);
                var salt = Convert.FromBase64String(parts[1]);
                var hash = Convert.FromBase64String(parts[2]);

                using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, iterations, System.Security.Cryptography.HashAlgorithmName.SHA256);
                var candidate = pbkdf2.GetBytes(hash.Length);
                return candidate.SequenceEqual(hash);
            }
            catch
            {
                return false;
            }
        }
    }
}
