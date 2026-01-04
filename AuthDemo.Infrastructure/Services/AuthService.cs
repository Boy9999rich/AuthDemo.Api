using AuthDemo.Application.Dtos.Auth;
using AuthDemo.Application.Interfaces.Services;
using AuthDemo.Domain.Entities;
using AuthDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuthDemo.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var hash = Hash(dto.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email && x.PasswordHash == hash);

            if (user == null)
                throw new Exception("Invalid credentials");

            return _jwtService.GenerateToken(user);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                throw new Exception("User already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = Hash(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        private static string Hash(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
