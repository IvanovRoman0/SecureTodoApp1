using Microsoft.EntityFrameworkCore;
using SecureTodoApp.Core.Models;
using SecureTodoApp.Data;
using SecureTodoApp.Services.Interfaces;

namespace SecureTodoApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public (bool success, string message) Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (false, "Имя пользователя и пароль не могут быть пустыми");

            if (_context.Users.Any(u => u.Username == username))
                return (false, "Пользователь с таким именем уже существует");

            string salt = BCrypt.Net.BCrypt.GenerateSalt();
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password + salt);

            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Salt = salt,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return (true, "Пользователь успешно зарегистрирован");
        }

        public (bool success, User? user, string message) Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
                return (false, null, "Пользователь не найден");

            bool isValid = BCrypt.Net.BCrypt.Verify(password + user.Salt, user.PasswordHash);

            if (!isValid)
                return (false, null, "Неверный пароль");

            return (true, user, "Успешный вход");
        }
    }
}