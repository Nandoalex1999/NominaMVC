using System;
using System.ComponentModel.DataAnnotations;

namespace NominaMVC.Models
{
    public class LogAuditoriaSalarios
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string usuario { get; set; } = string.Empty;

        [Required]
        public DateTime fechaActualizacion { get; set; }

        [Required]
        public string detalleCambio { get; set; } = string.Empty;

        [Required]
        public decimal salario { get; set; }

        [Required]
        public int emp_no { get; set; }
    }
}