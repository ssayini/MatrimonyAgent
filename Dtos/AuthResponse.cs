namespace MatriProfileService.Dtos
    {
    public class AuthResponse
        {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        }
    }
