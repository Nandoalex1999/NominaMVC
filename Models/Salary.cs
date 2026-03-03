using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NominaMVC.Models
{
    public class Salary
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int emp_no { get; set; }

        [Required]
        public decimal salary { get; set; }

        [Required]
        public DateTime from_date { get; set; }

        public DateTime? to_date { get; set; }

        [ForeignKey("emp_no")]
        public Employee? Employee { get; set; }
    }
}