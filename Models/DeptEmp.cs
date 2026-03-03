using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NominaMVC.Models
{
    public class DeptEmp
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int emp_no { get; set; }

        [Required]
        public int dept_no { get; set; }

        [Required]
        public DateTime from_date { get; set; }

        public DateTime? to_date { get; set; }

        // Relaciones
        [ForeignKey("emp_no")]
        public Employee? Employee { get; set; }

        [ForeignKey("dept_no")]
        public Department? Department { get; set; }
    }
}