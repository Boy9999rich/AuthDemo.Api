using AuthDemo.Application.Interfaces.Services;
using AuthDemo.Domain.Entities;

namespace AuthDemo.Infrastructure.Services;

public class JwtService : IJwtService
{
    public string GenerateToken(User user)
    {
        throw new NotImplementedException();
    }
}
