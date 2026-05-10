using System.ComponentModel.DataAnnotations;

namespace LabExam1.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        public required string FirstName { get; set; }

        [Required]
        public required string LastName { get; set; }

        public required string Position { get; set; }
        public required string Department { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DailyRate { get; set; }

        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
    }
}