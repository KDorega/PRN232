using System.ComponentModel.DataAnnotations;


namespace CompanyEmployees.Entities
{
    public class Company
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        public string Country { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }
}