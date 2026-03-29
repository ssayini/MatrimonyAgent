namespace MatriProfileService.Dtos
    {
    public class MatriProfileResponse
        {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public int Age { get; set; }
        public string? Gender { get; set; }

        public string? Location { get; set; }

        public static MatriProfileResponse FromEntity(Entities.MatriProfile profile)
            {
            return new MatriProfileResponse
                {
                Id = profile.Id,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Age = profile.Age,
                Gender = profile.Gender,
                Location = profile.Location
                };
            }

        }
    }
