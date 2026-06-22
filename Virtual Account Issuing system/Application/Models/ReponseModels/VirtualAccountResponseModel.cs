namespace Virtual_Account_Issuing_system.Application.Models.ReponseModels
{
    public class VirtualAccountResponseModel
    {
        public string AccountId { get; set; }
        public string MerchantReference { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public bool IsSuccessful { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string AccountType { get; set; }
        public VirtualAccountResponseModel Failure(string message = null)
        {
            return new VirtualAccountResponseModel
            { 
                ResponseCode = "91",
                ResponseMessage = message ?? "Failed",
                IsSuccessful = false,
            };

        }
    }
}
