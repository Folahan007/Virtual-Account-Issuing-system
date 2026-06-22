using Microsoft.EntityFrameworkCore;
using Virtual_Account_Issuing_system.Infrastructure.Database;

namespace Virtual_Account_Issuing_system.Application.Tools
{
    public class BankHelper
    {
        private AppDbContext context;

        public BankHelper(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<long> GetNewAccountNumber()
        {
            try
            {
                var connection = context.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "SELECT NEXT VALUE FOR VirtualAccountSequence";

                var result = await command.ExecuteScalarAsync();

                if (result == null || result == DBNull.Value)
                {
                    throw new Exception("Sequence returned null value.");
                }

                return Convert.ToInt64(result);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to generate account number", ex);
            }
        }
    }
}
