using Virtual_Account_Issuing_system.Application.Models.ReponseModels;
using Virtual_Account_Issuing_system.Domain.Enums;

namespace Virtual_Account_Issuing_system.Domain.Entities
{
    public class VirtualAccount
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string AccountId { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string MerchantReference { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ActivatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public VirtualAccountResponseModel VirtualAccountResponse()
        {
            return new VirtualAccountResponseModel
            {
                AccountName = AccountName,
                AccountNumber = AccountNumber,
                ResponseCode = "00",
                AccountType = Type.ToString(),
                ResponseMessage = "Successful",
                MerchantReference = MerchantReference,
                AccountId = AccountId,
                IsSuccessful = true,
            };
        }

        public CreateVirtualAccountResponseModel CreateVirtualAccountResponse()
        {
            return new CreateVirtualAccountResponseModel
            {
                AccountName = AccountName,
                AccountNumber = AccountNumber,
                ResponseCode = "00",
                AccountType = Type.ToString(),
                ResponseMessage = "Successful",
                MerchantReference = MerchantReference,
                AccountId = AccountId,
                Status = Status,
                IsSuccessful = true,

            };
        }
    }

}
