using CompanyEmployees.Contracts;
using CompanyEmployees.Entities;

namespace CompanyEmployees.Repository
{
    public class CompanyRepository : ICompanyRepository
    {
        private RepositoryContext _context;

        public CompanyRepository(RepositoryContext context)
        {
            _context = context;
        }

        public IEnumerable<Company> GetAllCompanies()
        {
            return _context.Companies.ToList();
        }

        public Company GetCompanyById(Guid companyId)
        {
            return _context.Companies.FirstOrDefault(c => c.Id == companyId);
        }

        public void CreateCompany(Company company)
        {
            _context.Companies.Add(company);

            _context.SaveChanges();
        }
    }
}