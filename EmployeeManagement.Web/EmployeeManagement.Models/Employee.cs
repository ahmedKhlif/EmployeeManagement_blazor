using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required(ErrorMessage = "Le prénom est requis.")]
        [MinLength(2, ErrorMessage = "Le prénom doit comporter au moins 2 caractères.")]
        [MaxLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Le nom de famille est requis.")]
        [MinLength(2, ErrorMessage = "Le nom doit comporter au moins 2 caractères.")]
        [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
        [MaxLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "La date de naissance est requise.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateOfBrith { get; set; }
        [Required(ErrorMessage = "Le genre est requis.")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Le département est requis.")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        [Display(Name = "Photo")]
        [MaxLength(250, ErrorMessage = "Le chemin de la photo ne peut pas dépasser 250 caractères.")]
        public string PhotoPath { get; set; }
    }
    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
