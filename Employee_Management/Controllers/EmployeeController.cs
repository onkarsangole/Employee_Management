using Employee_Management.Data;
using Employee_Management.DTOs;
using Employee_Management.Models;
using Employee_Management.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    //private readonly ApplicationDbContext _context;
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeService _service;
        public EmployeeController(ApplicationDbContext context,IEmployeeService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employee = await _service.GetEmployeesAsync();
            return Ok(employee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        { 
            var employee = await _service.GetEmployeeByIdAsync(id);
            if (employee == null) {
                return NotFound();
            }
            return Ok(employee);

        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateDto dto) { 
            var createEmployee = await _service.CreateEmployeeAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createEmployee.Id },
                createEmployee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest();
            }
            await _service.UpdateEmployeeAsync(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteEmployeeAsync(id);
            return NoContent();
        }

        [HttpGet("measurements")]
        public async Task<IActionResult> FindMeasurements()
        {
            var data = await _context.Measurements.Include(x => x.Machine).ToListAsync();
            return Ok(data);
        }
    }
}
