namespace Virtual_Account_Issuing_system.Application.Models.RequestModels
{
    public class CreateVirtualAccountRequestModel
    {
        public string accountName { get; set; }
        public string accountType { get; set; }
        public string MerchantId { get; set; }
        public string? AccountId { get; set; }
    }
}
