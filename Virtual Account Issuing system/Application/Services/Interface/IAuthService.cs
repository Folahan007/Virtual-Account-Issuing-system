using Virtual_Account_Issuing_system.Application.Models.ReponseModels;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;

namespace Virtual_Account_Issuing_system.Application.Services.Interface
{
    public interface IAuthService
    {
        Task<ApiResponse<string>> Register(RegisterRequestModel request);
        Task<ApiResponse<LoginResponseModel>> Login(LoginRequestModel request);
    }
}
