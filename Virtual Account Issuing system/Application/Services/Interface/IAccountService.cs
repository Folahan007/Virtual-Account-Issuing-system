using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Issuing_system.Application.Models.ReponseModels;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;
using Virtual_Account_Issuing_system.Domain.Entities;

namespace Virtual_Account_Issuing_system.Application.Services.Interface
{
    public interface IAccountService
    {
        Task<ApiResponse<VirtualAccountResponseModel>> GetVirtualAccount(VirtualAccountRequestModel request);
        Task<ApiResponse<CreateVirtualAccountResponseModel>> CreateVirtualAccount(CreateVirtualAccountRequestModel request);
        Task<object> ActivateVirtualAccount(ActivateVirtualAccountRequestModel request);
        Task<object> CloseVirtualAccount(ActivateVirtualAccountRequestModel request);
        Task<object> SendNotification(ActivateVirtualAccountRequestModel request);

    }
}
