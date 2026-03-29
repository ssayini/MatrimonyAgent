using System.ComponentModel.DataAnnotations;

namespace MatriProfileService.Dtos
    {
    public class CreateMatriProfileRequest
        {
        [Required, MaxLength(60)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string LastName { get; set; } = string.Empty;
        
        [Range(18, 80)]
        public int Age { get; set; }

        [Required, MaxLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Location { get; set; } = string.Empty;
        }
    }
