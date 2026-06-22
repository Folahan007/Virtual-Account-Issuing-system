using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Virtual_Account_Issuing_system.Domain.Entities;

namespace Virtual_Account_Issuing_system.Infrastructure.Database
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<VirtualAccount> VirtualAccount { get; set; }
        public DbSet<PTSP_Entry> PTSP_Entries { get; set; }

        // public DbSet<Transaction> Transactions { get; set; }

    }
}
