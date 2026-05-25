using BusinessObjects;
using BusinessObjects.Models;
using DataAccessObjects;

namespace Repositories
{
    public class AccountRepository : IAccountRepository
    {
        public AccountMember GetAccount(string email, string password)
            => AccountDAO.GetAccount(email, password);
    }
}