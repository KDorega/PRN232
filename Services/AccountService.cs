using BusinessObjects;
using BusinessObjects.Models;
using Repositories;

namespace Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository iAccountRepository;

        public AccountService()
        {
            iAccountRepository = new AccountRepository();
        }

        public AccountMember GetAccount(string email, string password)
            => iAccountRepository.GetAccount(email, password);
    }
}