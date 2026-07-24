namespace ProductManagementSystem.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(string userId, string userName, IList<string> roles);
    string GenerateRefreshToken();
}
