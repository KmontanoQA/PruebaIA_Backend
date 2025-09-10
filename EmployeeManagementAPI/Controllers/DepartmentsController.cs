using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagementAPI.Services;
using EmployeeManagementAPI.Models.DTOs;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly DepartmentService _departmentService;

        public DepartmentsController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            try
            {
                var departments = await _departmentService.GetDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error retrieving departments"
                );
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            try
            {
                var department = await _departmentService.GetDepartmentByIdAsync(id);
                if (department == null)
                {
                    return NotFound(new { message = "Department not found" });
                }

                return Ok(department);
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error retrieving department"
                );
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var department = await _departmentService.CreateDepartmentAsync(createDto);
                return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, department);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error creating department"
                );
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var department = await _departmentService.UpdateDepartmentAsync(id, updateDto);
                if (department == null)
                {
                    return NotFound(new { message = "Department not found" });
                }

                return Ok(department);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error updating department"
                );
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var result = await _departmentService.DeleteDepartmentAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Department not found" });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error deleting department"
                );
            }
        }

        [HttpPatch("{id}/toggle-active")]
        public async Task<IActionResult> ToggleDepartmentActiveStatus(int id)
        {
            try
            {
                var result = await _departmentService.ToggleDepartmentActiveStatusAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Department not found" });
                }

                return Ok(new { message = "Department status updated successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Problem(
                    detail: ex.Message,
                    title: "Error updating department status"
                );
            }
        }
    }
}
