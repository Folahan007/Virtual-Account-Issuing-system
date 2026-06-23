using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;
using Virtual_Account_Issuing_system.Application.Services.Implementation;
using Virtual_Account_Issuing_system.Application.Services.Interface;


namespace Virtual_Account_Issuing_system.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AccountController : BaseController
    {
        private IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("get-virtual-account")]
        public async Task<IActionResult> GetVirtualAccount([FromBody] VirtualAccountRequestModel request)
        {
            var result = await accountService.GetVirtualAccount(request);
            return Response(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("generate-virtual-account")]
        public async Task<IActionResult> CreateVirtualAccount(CreateVirtualAccountRequestModel request)
        {
            var result = await accountService.CreateVirtualAccount(request);
            return Response(result);
        }

        [HttpPost("activate-virtual-account")]
        public async Task<IActionResult> ActivateVirtualAccount(ActivateVirtualAccountRequestModel request)
        {
            var result = await accountService.ActivateVirtualAccount(request);
            return Ok(result);
        }

        [HttpPost("close-virtual-account")]
        public async Task<IActionResult> CloseVirtualAccount(ActivateVirtualAccountRequestModel request)
        {
            var result = await accountService.CloseVirtualAccount(request);
            return Ok(result);
        }

        [HttpPost("Notif")]
        public async Task<IActionResult> SendNotification(ActivateVirtualAccountRequestModel request)
        {
            var result = await accountService.SendNotification(request);
            return Ok(result);
        }


    }
}
