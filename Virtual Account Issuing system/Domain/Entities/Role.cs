using System.ComponentModel.DataAnnotations.Schema;

namespace Virtual_Account_Issuing_system.Domain.Entities
{
    public class Role
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string? Permissions { get; set; }

        [ForeignKey("RoleId")]
        public ICollection<User> Users { get; set; }

    }
}
