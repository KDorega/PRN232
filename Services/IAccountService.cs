using BusinessObjects;
using BusinessObjects.Models;

namespace Services
{
    public interface IAccountService
    {
        AccountMember GetAccount(string email, string password);
    }
}