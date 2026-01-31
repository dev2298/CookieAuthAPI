# 🔐 Cookie Authentication API - ASP.NET Core

A production-ready **Cookie-based Authentication & Authorization API** built with ASP.NET Core 8.0, demonstrating industry-standard security practices and clean architecture.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

## 🌟 Features

- ✅ **Cookie-based Authentication** - Secure, HttpOnly cookies with encryption
- ✅ **Role-Based Authorization** - Admin, Manager, and User roles
- ✅ **Claims-Based Identity** - Flexible permission system
- ✅ **Session Management** - Login, logout, and session refresh
- ✅ **Password Security** - BCrypt hashing with work factor 12
- ✅ **CORS Support** - Configured for frontend integration
- ✅ **Swagger UI** - Interactive API documentation
- ✅ **Production-Ready** - Security best practices implemented

## 🚀 Quick Start

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later

### Installation
```bash
# Clone the repository
git clone https://github.com/dev2298/CookieAuthAPI.git
cd CookieAuthAPI

# Restore dependencies
dotnet restore

# Trust HTTPS certificate (first time only)
dotnet dev-certs https --trust

# Run the application
dotnet run

# Access Swagger UI
open http://localhost:5000/swagger
```

## 🎯 Demo Users

| Email | Password | Role | Permissions |
|-------|----------|------|-------------|
| `admin@example.com` | `Admin@123` | Admin | ViewReports, ManageUsers, DeleteUsers |
| `manager@example.com` | `Manager@123` | Manager | ViewReports, ManageTeam |
| `user@example.com` | `User@123` | User | None |

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - Login with credentials
- `POST /api/auth/logout` - Logout current user
- `GET /api/auth/me` - Get current user info
- `POST /api/auth/refresh` - Refresh session

### Resources (Authorization Examples)
- `GET /api/resources/health` - Health check (no auth)
- `GET /api/resources/public` - Any authenticated user
- `GET /api/resources/admin` - Admin role only
- `GET /api/resources/manager` - Manager or Admin
- `GET /api/resources/reports` - Requires ViewReports permission

## 🧪 Quick Test
```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"Admin@123","rememberMe":false}' \
  -c cookies.txt

# Access protected resource
curl http://localhost:5000/api/resources/admin -b cookies.txt
```

## 🏗️ Architecture
```
CookieAuthAPI/
├── Controllers/      # API endpoints
├── Services/        # Business logic
├── Models/          # Data models
├── DTOs/            # Data transfer objects
├── Authorization/   # Custom authorization
└── docs/            # Comprehensive documentation
```

## 🔐 Security Features

- **HttpOnly Cookies** - Prevents XSS attacks
- **Secure Flag** - HTTPS-only transmission  
- **SameSite=Strict** - CSRF protection
- **BCrypt Hashing** - Industry-standard password security
- **Claims-Based Identity** - Fine-grained access control
- **Encrypted Cookies** - ASP.NET Data Protection

## 📖 Documentation

Detailed guides available in the `docs/` directory:

- [Implementation Guide](docs/IMPLEMENTATION_GUIDE.md) - Step-by-step setup
- [Architecture Overview](docs/ARCHITECTURE_EXPLAINED.md) - System design
- [Testing Guide](docs/TESTING_GUIDE.md) - Frontend integration
- [Advanced Patterns](docs/ADVANCED_PATTERNS.md) - Production features
- [Troubleshooting](docs/TROUBLESHOOTING.md) - Common issues

## 🎨 Frontend Integration
```javascript
// React/JavaScript example
const response = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    credentials: 'include', // Important for cookies!
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password, rememberMe: false })
});
```

See [TESTING_GUIDE.md](docs/TESTING_GUIDE.md) for complete examples.

## 🚀 Production Checklist

- [ ] Replace in-memory storage with database
- [ ] Implement user registration
- [ ] Add email verification
- [ ] Implement password reset
- [ ] Add refresh tokens
- [ ] Implement MFA
- [ ] Add rate limiting
- [ ] Configure Redis for distributed caching

See [ADVANCED_PATTERNS.md](docs/ADVANCED_PATTERNS.md) for implementation.

## 🤝 Contributing

Contributions welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

## 📝 License

MIT License - see [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
- [BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)
- [Swagger/OpenAPI](https://swagger.io/)

---

⭐ **Star this repo if you found it helpful!**

**Developer:** [@dev2298](https://github.com/dev2298)

**Made with ❤️ using ASP.NET Core 8.0**
```