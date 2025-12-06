using Home_furnishings.Models;

namespace Home_furnishings.Services
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(ApplicationUser user);
    }
}