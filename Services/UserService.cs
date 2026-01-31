using CookieAuthAPI.Models;

namespace CookieAuthAPI.Services;

public interface IUserService
{
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetUserByIdAsync(int id);
    Task<User> CreateUserAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}

public class UserService : IUserService
{
    private readonly List<User> _users;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IPasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
        
        // Seed demo users
        _users = new List<User>
        {
            new User
            {
                Id = 1,
                Name = "Admin User",
                Email = "admin@example.com",
                PasswordHash = _passwordHasher.HashPassword("Admin@123"),
                Role = "Admin",
                EmailVerified = true,
                Permissions = new List<string> { "ViewReports", "ManageUsers", "DeleteUsers" }
            },
            new User
            {
                Id = 2,
                Name = "Manager User",
                Email = "manager@example.com",
                PasswordHash = _passwordHasher.HashPassword("Manager@123"),
                Role = "Manager",
                EmailVerified = true,
                Permissions = new List<string> { "ViewReports", "ManageTeam" }
            },
            new User
            {
                Id = 3,
                Name = "Regular User",
                Email = "user@example.com",
                PasswordHash = _passwordHasher.HashPassword("User@123"),
                Role = "User",
                EmailVerified = true,
                Permissions = new List<string> { }
            }
        };
    }

    public Task<User?> GetUserByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(user);
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }

    public Task<User> CreateUserAsync(User user)
    {
        user.Id = _users.Max(u => u.Id) + 1;
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return Task.FromResult(_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
    }
}