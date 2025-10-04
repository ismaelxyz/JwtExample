using System.ComponentModel.DataAnnotations;

namespace JwtExample.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Alias { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        // Stored password hash (do not store plain text passwords)
        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Age { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        // Path to the uploaded avatar file (relative to wwwroot/uploads)
        [StringLength(500)]
        public string? AvatarPath { get; set; }
    }
}
