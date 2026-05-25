using BusinessObjects;
using BusinessObjects.Models;

namespace DataAccessObjects
{
    public class AccountDAO
    {
        public static AccountMember GetAccount(string email, string password)
        {
            AccountMember account = null;

            try
            {
                using var context = new MyStoreDBContext();

                account = context.AccountMembers
                    .SingleOrDefault(a =>
                        a.EmailAddress == email &&
                        a.MemberPassword == password);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return account;
        }
    }
}