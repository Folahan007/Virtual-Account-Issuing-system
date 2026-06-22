using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;
using Virtual_Account_Issuing_system.Application.Services.Interface;

namespace Virtual_Account_Issuing_system.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestModel request)
        {
            var response = await authService.Register(request);
            return Response(response);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestModel request)
        {
            var response = await authService.Login(request);
            return Response(response);
        }
    }
}
