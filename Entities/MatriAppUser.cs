using System.ComponentModel.DataAnnotations;

namespace MatriProfileService.Entities
    {
    public class MatriAppUser
        {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Example roles: User, Admin
        [Required, MaxLength(20)]
        public string Role { get; set; } = "User";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        }
    }
