using EmployeeManagement.Web.Services;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
namespace EmployeeManagement.Web.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        public Employee Employee { get; set; } = new Employee();
        [Inject]
        public IEmployeeService EmployeeService { get; set; }
        [Parameter]
        public string Id { get; set; }
        protected async override Task OnInitializedAsync()
        {
            Id = Id ?? "1";
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));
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
