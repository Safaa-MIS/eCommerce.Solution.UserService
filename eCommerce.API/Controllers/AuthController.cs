using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")] // api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsersService _usersService;
        public AuthController(IUsersService usersService)
        {
            _usersService = usersService;
        }
        [HttpPost("register")] // api/auth/register
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            //check for invalid registerRequest
            if (registerRequest == null)
            {
                return BadRequest("Invalid register request");
            }
            //call the usersservice to handel registeration
            AuthenticationResponse? authenticationResponse = await _usersService.Register(registerRequest);
            if (authenticationResponse == null || authenticationResponse.Success == false)
            {
                return BadRequest(authenticationResponse);
            }
            
            return Ok(authenticationResponse);
        }
        [HttpPost("login")] // api/auth/login
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            if (loginRequest == null)
            {
                return BadRequest();    
            }
            AuthenticationResponse? authenticationResponse = await _usersService.Login(loginRequest);
            if(authenticationResponse == null || authenticationResponse.Success == false)
            {
                return Unauthorized(authenticationResponse);
            }
            return Ok(authenticationResponse);
        }
    }
}
