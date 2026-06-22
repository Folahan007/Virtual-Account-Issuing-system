namespace Virtual_Account_Issuing_system.Application.Models.RequestModels
{
    public class ActivateVirtualAccountRequestModel
    {
        public string Id { get; set; }
        public string accountNumber {  get; set; }
        public string type { get; set; }
        public string MerchantId { get; set; }

    }
}
