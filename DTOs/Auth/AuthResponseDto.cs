namespace Home_furnishings.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public List<string> Roles { get; set; }
        public DateTime Expiration { get; set; }
    }
}