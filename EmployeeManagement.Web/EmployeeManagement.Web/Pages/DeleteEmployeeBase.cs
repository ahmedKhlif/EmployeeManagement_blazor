using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class DeleteEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }
        public Employee Employee { get; set; } = new Employee();
        [Inject]
        public IDepartmentService DepartmentService { get; set; }

        public List<Department> Departments { get; set; } = new List<Department>();
        public string DepartmentId
        {
            get; set;
        }
        [Parameter]
        public string Id { get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));
            DepartmentId = Employee.DepartmentId.ToString();
            Departments = (await DepartmentService.GetDepartments()).ToList();
        }
        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(Employee.EmployeeId);
            NavigationManager.NavigateTo("/EmployeeList");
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
