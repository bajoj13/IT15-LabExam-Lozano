using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LabExam1.Models
{
    public class Payroll
    {
        public int PayrollId { get; set; }

        public int EmployeeId { get; set; }

        [ValidateNever]
        public Employee? Employee { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Range(0, 31)]
        [Display(Name = "Days Worked")]
        public int DaysWorked { get; set; }

        [Display(Name = "Gross Pay")]
        public decimal GrossPay { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Deduction { get; set; }

        [Display(Name = "Net Pay")]
        public decimal NetPay { get; set; }
    }
}
