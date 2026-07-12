using Employee_Management.DTOs;
using Employee_Management.Models;
using Employee_Management.Repository;

namespace Employee_Management.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeCreateDto dto)
        {
            //if(employee.Salary <= 0)
            //{
            //    throw new Exception("Salary must be greater than zero");
            //}
            var employee = new Employee
            {
                Name = dto.Name,
                Department = dto.Department,
                Salary = dto.Salary
            };            
            
            employee = await _repository.AddAsync(employee);

            var response = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Department = employee.Department,
                Salary = employee.Salary
            };

            return response;
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<EmployeeResponseDto>> GetEmployeesAsync()
        {

            var employees = await _repository.GetAllAsync();
            var response = employees.Select(employee => new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Department = employee.Department,
                Salary = employee.Salary
            }).ToList();
            return response;
            //throw new Exception("Database connection failed.");
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _repository.UpdateAsync(employee);

        }
    }
}
