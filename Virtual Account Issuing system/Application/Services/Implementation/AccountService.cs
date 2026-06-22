using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Virtual_Account_Issuing_system.Application.Models.ReponseModels;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;
using Virtual_Account_Issuing_system.Application.Services.Interface;
using Virtual_Account_Issuing_system.Application.Tools;
using Virtual_Account_Issuing_system.Domain.Entities;
using Virtual_Account_Issuing_system.Domain.Enums;
using Virtual_Account_Issuing_system.Infrastructure.Database;

namespace Virtual_Account_Issuing_system.Application.Services.Implementation
{
    public class AccountService : IAccountService
    {
        private AppDbContext context;
        private BankHelper bankHelper;

        public AccountService(AppDbContext context, BankHelper bankHelper) 
        { 
            this.context = context;
            this.bankHelper = bankHelper;
        }
        public async Task<ApiResponse<VirtualAccountResponseModel>> GetVirtualAccount(VirtualAccountRequestModel request)
        {
            var virtualAccount = await context.VirtualAccount.FirstOrDefaultAsync(x => x.AccountId == request.AccountId && x.MerchantReference == request.MerchantId);
            if (virtualAccount == null)
            {
                return ApiResponse<VirtualAccountResponseModel>.Failure("Virtual account not found", StatusCodes.Status404NotFound); 
            }

            var response = virtualAccount.VirtualAccountResponse();

            return ApiResponse<VirtualAccountResponseModel>.Success(response, "Virtual account retrieved successfully");
        }

        public async Task<ApiResponse<CreateVirtualAccountResponseModel>> CreateVirtualAccount(CreateVirtualAccountRequestModel request)
        {
            try
            {
                var result = await bankHelper.GetNewAccountNumber();
                var newAccountNumber = result.ToString() ?? throw new InvalidOperationException("Failed to generate new account number");

                var existingAccount = await context.VirtualAccount.
                    FirstOrDefaultAsync(x => x.AccountNumber == newAccountNumber || x.AccountId == request.AccountId && x.MerchantReference == request.MerchantId);

                if (existingAccount != null)
                    return ApiResponse<CreateVirtualAccountResponseModel>.Failure("Account exists already");

                var now = DateTime.UtcNow;

                var virtualAccount = new VirtualAccount
                {
                    Id = Guid.NewGuid(),
                    AccountNumber = newAccountNumber,
                    AccountName = request.accountName,
                    AccountId = request.AccountId,
                    Type = request.accountType,
                    Status = VirtualAccountStatus.Active.ToString(),
                    MerchantReference = request.MerchantId,
                    CreatedAt = now,
                    ActivatedAt = now,
                    ExpiryDate = new DateTime(2099, 12, 31)
                };

                context.VirtualAccount.Add(virtualAccount);
                await context.SaveChangesAsync();

                var response = virtualAccount.CreateVirtualAccountResponse();

                return ApiResponse<CreateVirtualAccountResponseModel>.Success(response, "Virtual account created successfully");
            }

            catch (Exception ex)
            {
                return ApiResponse<CreateVirtualAccountResponseModel>.Failure("An error occurred while creating virtual account",
                    StatusCodes.Status500InternalServerError);
            }
        }

        public Task<object> ActivateVirtualAccount(ActivateVirtualAccountRequestModel request)
        {
            throw new NotImplementedException();
        }

        public Task<object> CloseVirtualAccount(ActivateVirtualAccountRequestModel request)
        {
            throw new NotImplementedException();
        }

        public Task<object> SendNotification(ActivateVirtualAccountRequestModel request)
        {
            throw new NotImplementedException();
        }
    }
}
