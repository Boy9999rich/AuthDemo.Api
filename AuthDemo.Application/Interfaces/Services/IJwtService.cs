using AuthDemo.Domain.Entities;

namespace AuthDemo.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}
