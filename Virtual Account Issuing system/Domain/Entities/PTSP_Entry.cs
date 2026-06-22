namespace Virtual_Account_Issuing_system.Domain.Entities
{
    public class PTSP_Entry
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ApiKey { get; set; }
        public string WebhookUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
