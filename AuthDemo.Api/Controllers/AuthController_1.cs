using AuthDemo.Application.Dtos.Auth;
using AuthDemo.Application.Interfaces.Services;
using AuthDemo.Infrastructure.Data;
using AuthDemo.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthDemo.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authservice;
        private readonly AppDbContext _context;
        private readonly IJwtService jwtService;

        public AuthController(IAuthService authservice, AppDbContext context, IJwtService jwtService)
        {
            this.authservice = authservice;
            _context = context;
            this.jwtService = jwtService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            await authservice.RegisterAsync(dto);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await authservice.LoginAsync(dto);
            return Ok(token);
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x =>
                    x.Token == refreshToken &&
                    !x.IsRevoked &&
                    x.ExpiresAt > DateTime.UtcNow);

            if (token == null)
                return Unauthorized();

            var newAccessToken = jwtService.GenerateToken(token.User);

            return Ok(new
            {
                accessToken = newAccessToken
            });
        }

    }
}
