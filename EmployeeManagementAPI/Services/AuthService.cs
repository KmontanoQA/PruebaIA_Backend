using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Models.DTOs;

namespace EmployeeManagementAPI.Services
{
    public class AuthService
    {
        private readonly EmployeeContext _context;
        private readonly JwtService _jwtService;

        public AuthService(EmployeeContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginRequest)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == loginRequest.Username && u.IsActive);

            if (user == null || !VerifyPassword(loginRequest.Password, user.PasswordHash))
            {
                return null;
            }

            // Update last login time
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);
            var expiresAt = DateTime.UtcNow.AddMinutes(30);

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = new UserInfoDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    IsActive = user.IsActive
                }
            };
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
        }

        public async Task<bool> ValidateUserAsync(int userId)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == userId && u.IsActive);
        }

        private static bool VerifyPassword(string password, byte[] hashedPassword)
        {
            // Convert byte[] back to string
            var storedPassword = System.Text.Encoding.UTF8.GetString(hashedPassword);
            
            // Check if it's a BCrypt hash (starts with $2a$, $2b$, etc.)
            if (storedPassword.StartsWith("$2"))
            {
                return BCrypt.Net.BCrypt.Verify(password, storedPassword);
            }
            
            // Otherwise, treat as plain text comparison
            return password == storedPassword;
        }

        public static byte[] HashPassword(string password)
        {
            // Hash password and convert to byte[]
            var hashString = BCrypt.Net.BCrypt.HashPassword(password);
            return System.Text.Encoding.UTF8.GetBytes(hashString);
        }
    }
}
