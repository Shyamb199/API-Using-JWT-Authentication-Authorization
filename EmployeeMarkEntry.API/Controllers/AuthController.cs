using EmployeeMarkEntry.Model.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMarkEntry.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        public AuthController(TokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginRequest model)
        {
            // 🔴 Replace with DB validation
            if (model.Username == "Employee" && model.Password == "Employee@123")
            {
                var token = _tokenService.GenerateToken(model.Username);

                return Ok(new
                {
                    Status = 200,
                    Token = token,
                    Message = "Login successful"
                });
            }

            return Unauthorized(new
            {
                Status = 401,
                Message = "Invalid username or password"
            });
        }
    }
}
