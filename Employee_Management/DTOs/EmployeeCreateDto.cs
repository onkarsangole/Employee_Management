using System.ComponentModel.DataAnnotations;

namespace Employee_Management.DTOs
{
    public class EmployeeCreateDto
    {
        [Required(ErrorMessage ="Employee name is required")]
        [StringLength(50,ErrorMessage ="Name cannot exceed 50 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Department is required.")]
        [StringLength(30)]
        public string Department { get; set; }
        [Range(1000,1000000,ErrorMessage ="Salary must 1000 and 1000000.")]
        public decimal Salary {  get; set; }
    }
}
