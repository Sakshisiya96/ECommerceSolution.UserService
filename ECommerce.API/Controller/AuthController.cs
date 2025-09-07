using ECOmmerce.Core.Dto;
using ECOmmerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECOmmerce.Core.Dto.R;

namespace ECommerce.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IUsersService userService,ILogger<AuthController> logger)
        {
            _logger = logger;
            _usersService=userService;
        }
        [HttpPost("register")] 
        public async Task<IActionResult> Register(RegisterRequets registerReq)
        {
            if (registerReq == null)
            {
                return BadRequest("Register Request cannot be null");
            }
           AuthenticationResponse? register= await _usersService.Register(registerReq);
            if (register == null || register.Success==false)
            {
                return BadRequest(register);
            }
            _logger.LogInformation("User Registered Successfully {Email}:", registerReq.Email);
           return Ok(register);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginReq)
        {
            if(loginReq == null)
            {
                return BadRequest(loginReq);
            }
            AuthenticationResponse? login = await _usersService.Login(loginReq);
            if(login==null || login.Success == false)
            {
                return Unauthorized(login);
            }
            return Ok(login);
        }
    }
}
