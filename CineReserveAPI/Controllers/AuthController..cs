using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // SIMPLE DEMO LOGIN (no DB yet)
            if (request.Username == "admin" && request.Password == "admin")
            {
                return Ok(new
                {
                    token = "fake-jwt-token",
                    role = "admin"
                });
            }

            return Unauthorized("Invalid credentials");
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}