using BusinessObjects;
using BusinessObjects.Models;

namespace Repositories
{
    public interface IAccountRepository
    {
        AccountMember GetAccount(string email, string password);
    }
}