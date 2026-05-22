using CompanyEmployees.Contracts;
using CompanyEmployees.DTO;
using CompanyEmployees.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers
{
    [Route("api/company")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyRepository _repository;

        public CompaniesController(ICompanyRepository repository)
        {
            _repository = repository;
        }

        // GET api/company
        [HttpGet]
        public IActionResult GetCompanies()
        {
            var companies = _repository.GetAllCompanies();

            return Ok(companies);
        }

        // GET api/company/{id}
        [HttpGet("{id}")]
        public IActionResult GetCompanyById(Guid id)
        {
            var company = _repository.GetCompanyById(id);

            if (company == null)
            {
                return NotFound();
            }

            return Ok(company);
        }

        // POST api/company
        [HttpPost]
        public IActionResult CreateCompany([FromBody] Company company)
        {
            if (company == null)
            {
                return BadRequest("Company object is null");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            company.Id = Guid.NewGuid();

            _repository.CreateCompany(company);

            return Ok(company);
        }
        [HttpGet("search")]
        public IActionResult SearchCompany(string country)
        {
            var companies = _repository
                .GetAllCompanies()
                .Where(c => c.Country == country);

            return Ok(companies);
        }
    }
}