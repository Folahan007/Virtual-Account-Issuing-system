namespace Virtual_Account_Issuing_system.Application.Models.ReponseModels
{
    public class CreateVirtualAccountResponseModel
    {
        public string BankCode { get; set; }
        public string AccountId { get; set; }
        public string MerchantReference { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string Status { get; set; }
        public string BankName { get; set; }
        public bool IsSuccessful { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string AccountType { get; set; }
    }
}
