using ARID.Models;
using ARID_Foundation_API.Data;
using ARID_Foundation_API.Models.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ARID_Foundation_API.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(LoginModel model);
        Task<AuthResponse> Register(RegisterModel model);
        Task CreateAdminUserIfNotExists();
        void Logout();
        Task<string> GenerateJwtToken(User user);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AuthResponse> Login(LoginModel model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null)
                throw new UnauthorizedAccessException("Invalid credentials");

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Invalid credentials");

            // Update last login time
            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var token = await GenerateJwtToken(user); // Added await here

            // Store token and roles in cookies
            SetAuthCookies(token, roles);

            return new AuthResponse
            {
                Username = user.UserName,
                Email = user.Email,
                Roles = roles.ToList(),
                Token = token
            };
        }

        public async Task<AuthResponse> Register(RegisterModel model)
        {
            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            // Add role to user
            if (!string.IsNullOrEmpty(model.Role))
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = await GenerateJwtToken(user); // Added await here

            // Store token and roles in cookies
            SetAuthCookies(token, roles);

            return new AuthResponse
            {
                Username = user.UserName,
                Email = user.Email,
                Roles = roles.ToList(),
                Token = token,
                    UserId = user.Id.ToString() // ← أضف هذا

            };
        }

        public async Task CreateAdminUserIfNotExists()
        {
            var adminEmail = "admin@arid.foundation";
            var adminUsername = "admin";
            var adminPassword = "Admin@1234"; // Should be changed after first login

            if (await _userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new User
                {
                    UserName = adminUsername,
                    Email = adminEmail,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        public void Logout()
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Path = "/",
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("auth_token", cookieOptions);
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("user_roles", cookieOptions);
        }

        private void SetAuthCookies(string token, IList<string> roles)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(7),
                HttpOnly = true,
                Path = "/",
                Secure = true, // مهم جداً لـ SameSite=None
                SameSite = SameSiteMode.None // تغيير من Strict إلى None
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append("auth_token", token, cookieOptions);

            if (roles.Any())
            {
                _httpContextAccessor.HttpContext?.Response.Cookies.Append(
                    "user_roles",
                    string.Join(",", roles),
                    cookieOptions);
            }
        }
        public async Task<string> GenerateJwtToken(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
    {
new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),          // معرف التوكن
        new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),                 // البريد الإلكتروني
        new Claim("userId", user.Id.ToString()),                                    // ✅ معرف المستخدم (custom claim)
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),                   // نفس المعرف ولكن بشكل رسمي
        new Claim(ClaimTypes.Name, user.UserName ?? "")                             // الاسم
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));                               // الأدوار
                claims.Add(new Claim("roles", role));                                       // ✅ custom roles claim (لدعم القراءة من Angular)
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["Jwt:ExpiryInDays"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}