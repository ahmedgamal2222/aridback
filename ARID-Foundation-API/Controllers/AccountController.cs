using ARID.Models;
using ARID_Foundation_API.Models.Auth;
using ARID_Foundation_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ARID_Foundation_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<User> _userManager; // Fixed declaration

        public AccountController(IAuthService authService, UserManager<User> userManager) // Fixed constructor parameter type
        {
            _authService = authService;
            _userManager = userManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel model)
        {
            var response = await _authService.Login(model);
            if (response == null)
                return Unauthorized();

            return Ok(response);
        }
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token claims" });

            if (!int.TryParse(userId, out int intUserId))
                return BadRequest(new { message = $"Invalid userId format: {userId}" });

            var user = await _userManager.FindByIdAsync(intUserId.ToString());
            if (user == null)
                return NotFound(new { message = "User not found" });

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new AuthResponse
            {
                Username = user.UserName,
                Email = user.Email,
                Roles = roles.ToList(),
                Token = null,
                UserId = user.Id.ToString()
            });
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            try
            {
                var response = await _authService.Register(model);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            _authService.Logout();
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpGet("check-admin")]
        [AllowAnonymous]
        public IActionResult CheckAdminExists()
        {
            // هذه فقط للفحص، يمكن إزالتها في الإنتاج
            return Ok(new { message = "API is running" });
        }
    }
}