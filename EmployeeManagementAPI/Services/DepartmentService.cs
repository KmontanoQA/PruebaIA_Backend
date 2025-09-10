using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Models.DTOs;

namespace EmployeeManagementAPI.Services
{
    public class DepartmentService
    {
        private readonly EmployeeContext _context;

        public DepartmentService(EmployeeContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync()
        {
            return await _context.Departments
                .Where(d => d.IsActive)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    IsActive = d.IsActive,
                    CreatedAt = d.CreatedAt,
                    EmployeeCount = d.Employees.Count(e => e.IsActive)
                })
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return null;

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = department.Employees.Count(e => e.IsActive)
            };
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDto)
        {
            // Check if department name already exists
            var existingDepartment = await _context.Departments
                .AnyAsync(d => d.Name.ToLower() == createDto.Name.ToLower());

            if (existingDepartment)
            {
                throw new InvalidOperationException("Department with the same name already exists.");
            }

            var department = new Department
            {
                Name = createDto.Name,
                Description = createDto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = 0
            };
        }

        public async Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDto)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return null;

            // Check if department name already exists (excluding current department)
            var existingDepartment = await _context.Departments
                .AnyAsync(d => d.Id != id && d.Name.ToLower() == updateDto.Name.ToLower());

            if (existingDepartment)
            {
                throw new InvalidOperationException("Department with the same name already exists.");
            }

            department.Name = updateDto.Name;
            department.Description = updateDto.Description;
            department.IsActive = updateDto.IsActive;


            await _context.SaveChangesAsync();

            // Get employee count
            var employeeCount = await _context.Employees
                .CountAsync(e => e.DepartmentId == id && e.IsActive);

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                EmployeeCount = employeeCount
            };
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return false;

            // Check if department has active employees
            if (department.Employees.Any(e => e.IsActive))
            {
                throw new InvalidOperationException("Cannot delete department with active employees.");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleDepartmentActiveStatusAsync(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return false;

            // If deactivating, check if department has active employees
            if (department.IsActive && department.Employees.Any(e => e.IsActive))
            {
                throw new InvalidOperationException("Cannot deactivate department with active employees.");
            }

            department.IsActive = !department.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
