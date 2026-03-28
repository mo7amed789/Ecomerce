using Commerce.Security.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Commerce.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login()
        {
            var deviceId = Request.Headers["Device-Id"].ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _auth.Login("user1", "User", deviceId, ip);
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            var deviceId = Request.Headers["Device-Id"].ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _auth.Refresh(refreshToken, deviceId, ip);
            return Ok(result);
        }
    }
}