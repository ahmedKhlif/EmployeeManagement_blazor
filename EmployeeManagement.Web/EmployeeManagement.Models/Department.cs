using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        [Required(ErrorMessage = "Le nom du département est requis.")]
        [MaxLength(50, ErrorMessage = "Le nom du département ne peut pas dépasser 50 caractères.")]
        public string DepartmentName { get; set; }
    }
}
