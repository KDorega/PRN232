using CompanyEmployees.Entities;

namespace CompanyEmployees.Contracts
{
    public interface ICompanyRepository
    {
        IEnumerable<Company> GetAllCompanies();

        Company GetCompanyById(Guid companyId);

        void CreateCompany(Company company);
    }
}   