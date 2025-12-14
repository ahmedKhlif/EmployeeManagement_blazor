using EmployeeManagement.Web.Services;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AutoMapper;
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Components.Forms;


namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }
        public Employee Employee { get; set; } = new Employee();

        [Inject]
        public IDepartmentService DepartmentService { get; set; }
        public List<Department> Departments { get; set; } = new List<Department>();
        public string DepartmentId { get; set; }
        [Parameter]
        public string Id { get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        [Inject]
        public IMapper Mapper { get; set; }
        public EditEmployeeModel EditEmployeeModel { get; set; } = new EditEmployeeModel();
        public string ImagePreview { get; set; } = string.Empty;
        public string ValidationMessage { get; set; } = string.Empty;
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        
        private IBrowserFile selectedFile;
        
        protected async override Task OnInitializedAsync()
        {
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));
            Departments = (await DepartmentService.GetDepartments()).ToList();
            DepartmentId = Employee.Department?.DepartmentId.ToString() ?? Employee.DepartmentId.ToString();

            Mapper.Map(Employee, EditEmployeeModel);
        }
        protected async Task HandleValidSubmit()
        {
            EditEmployeeModel.DepartmentId = int.Parse(DepartmentId);
            Mapper.Map(EditEmployeeModel, Employee);
            
            if (selectedFile != null)
            {
                try
                {
                    using var stream = selectedFile.OpenReadStream(MaxFileSize);
                    var uploadedPath = await EmployeeService.UploadImage(stream, selectedFile.Name, selectedFile.ContentType);
                    if (!string.IsNullOrEmpty(uploadedPath))
                    {
                        Employee.PhotoPath = uploadedPath;
                    }
                }
                catch (Exception ex)
                {
                    ValidationMessage = $"Erreur lors de l'upload de l'image: {ex.Message}";
                    return;
                }
            }
            
            var result = await EmployeeService.UpdateEmployee(Employee);
            if (result != null)
            {
                NavigationManager.NavigateTo("/EmployeeList");
            }
        }
        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(Employee.EmployeeId);
            NavigationManager.NavigateTo("/EmployeeList");
        }

        protected async Task HandleFileSelection(InputFileChangeEventArgs e)
        {
            ValidationMessage = string.Empty;
            var file = e.File;

            if (file == null) return;

            var extension = Path.GetExtension(file.Name).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                ValidationMessage = $"Type de fichier non autorisé. Formats acceptés: {string.Join(", ", AllowedExtensions)}";
                ImagePreview = string.Empty;
                selectedFile = null;
                return;
            }

            if (file.Size > MaxFileSize)
            {
                ValidationMessage = $"Le fichier est trop volumineux. Taille maximale: {MaxFileSize / (1024 * 1024)} MB";
                ImagePreview = string.Empty;
                selectedFile = null;
                return;
            }

            try
            {
                selectedFile = file;
                
                var buffer = new byte[file.Size];
                await file.OpenReadStream(MaxFileSize).ReadAsync(buffer);
                var base64 = Convert.ToBase64String(buffer);
                ImagePreview = $"data:{file.ContentType};base64,{base64}";
            }
            catch (Exception ex)
            {
                ValidationMessage = $"Erreur lors du chargement de l'image: {ex.Message}";
                ImagePreview = string.Empty;
                selectedFile = null;
            }
        }

        protected string GetImageUrl(string photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return "https://localhost:7126/images/nophoto.png";
            }

            if (photoPath.StartsWith("images/"))
            {
                return $"https://localhost:7126/{photoPath}";
            }

            if (photoPath.StartsWith("http://") || photoPath.StartsWith("https://"))
            {
                return photoPath;
            }

            return $"https://localhost:7126/images/{photoPath}";
        }
    }
}