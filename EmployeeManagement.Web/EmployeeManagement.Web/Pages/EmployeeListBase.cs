using EmployeeManagement.Web.Services;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeListBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }
        public IEnumerable<Employee> Employees { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Employees = new List<Employee>();
            Employees = (await EmployeeService.GetEmployees()).ToList();
        }

        protected string GetImageUrl(string photoPath)
        {
            const string apiBaseUrl = "http://localhost:5085";
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return $"{apiBaseUrl}/images/nophoto.png";
            }

            if (photoPath.StartsWith("images/"))
            {
                return $"{apiBaseUrl}/{photoPath}";
            }

            if (photoPath.StartsWith("http://") || photoPath.StartsWith("https://"))
            {
                return photoPath;
            }

            return $"{apiBaseUrl}/images/{photoPath}";
        }
    }
}
