using AuthDemo.Application.Interfaces.Services;
using AuthDemo.Infrastructure.Services;

namespace AuthDemo.Api.Configurations
{
    public static class DependencyInjectionConfiguration
    {
        public static void ConfigureDI(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtService, JwtService>();
        }
    }
}
