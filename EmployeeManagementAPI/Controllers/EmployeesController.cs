using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementAPI.Services;
using EmployeeManagementAPI.Models.DTOs;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeesController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees([FromQuery] EmployeeSearchDto searchDto)
        {
            try
            {
                var result = await _employeeService.GetEmployeesAsync(searchDto);
                
                // Add X-Total-Count header as required
                Response.Headers.Add("X-Total-Count", result.Total.ToString());
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error retrieving employees"
                );
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error retrieving employee"
                );
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var employee = await _employeeService.CreateEmployeeAsync(createDto);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error creating employee"
                );
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var employee = await _employeeService.UpdateEmployeeAsync(id, updateDto);
                if (employee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                return Ok(employee);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error updating employee"
                );
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var result = await _employeeService.DeleteEmployeeAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error deleting employee"
                );
            }
        }

        [HttpPatch("{id}/toggle-active")]
        public async Task<IActionResult> ToggleEmployeeActiveStatus(int id)
        {
            try
            {
                var result = await _employeeService.ToggleEmployeeActiveStatusAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                return Ok(new { message = "Employee status updated successfully" });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error updating employee status"
                );
            }
        }
    }
}
