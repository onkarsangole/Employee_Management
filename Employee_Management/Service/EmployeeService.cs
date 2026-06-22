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

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            if(employee.Salary <= 0)
            {
                throw new Exception("Salary must be greater than zero");
            }
            return await _repository.AddAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _repository.updateAsync(employee);

        }
    }
}
