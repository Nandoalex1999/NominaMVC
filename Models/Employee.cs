using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NominaMVC.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int emp_no { get; set; }

        [Required]
        public string ci { get; set; } = string.Empty;

        [Required]
        public DateTime birth_date { get; set; }

        [Required]
        public string first_name { get; set; } = string.Empty;

        [Required]
        public string last_name { get; set; } = string.Empty;

        [Required]
        public string gender { get; set; } = string.Empty;

        [Required]
        public DateTime hire_date { get; set; }

        public string? correo { get; set; }
    }
}