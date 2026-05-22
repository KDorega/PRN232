using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        public string Position { get; set; }

        public Guid CompanyId { get; set; }

        public Company? Company { get; set; }
    }
}