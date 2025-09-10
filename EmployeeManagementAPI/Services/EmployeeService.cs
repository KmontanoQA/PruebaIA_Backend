using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Models.DTOs;

namespace EmployeeManagementAPI.Services
{
    public class EmployeeService
    {
        private readonly EmployeeContext _context;

        public EmployeeService(EmployeeContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(EmployeeSearchDto searchDto)
        {
            var query = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(e => 
                    e.FirstName.ToLower().Contains(searchTerm) ||
                    e.LastName.ToLower().Contains(searchTerm) ||
                    e.DocumentNumber.Contains(searchTerm) ||
                    e.Email.ToLower().Contains(searchTerm));
            }

            if (searchDto.DepartmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == searchDto.DepartmentId.Value);
            }

            if (searchDto.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == searchDto.IsActive.Value);
            }

            // Get total count
            var total = await query.CountAsync();

            // Apply pagination
            var employees = await query
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    DocumentNumber = e.DocumentNumber,
                    Email = e.Email,
                    Phone = e.Phone,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    TerminationDate = e.TerminationDate,
                    IsActive = e.IsActive,
                    Notes = e.Notes,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.Name,
                    FullName = e.FirstName + " " + e.LastName,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt
                })
                .ToListAsync();

            return new PagedResult<EmployeeDto>
            {
                Items = employees,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                Total = total
            };
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DocumentNumber = employee.DocumentNumber,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                TerminationDate = employee.TerminationDate,
                IsActive = employee.IsActive,
                Notes = employee.Notes,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name,
                FullName = employee.FirstName + " " + employee.LastName,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto)
        {
            // Check if document number or email already exists
            var existingEmployee = await _context.Employees
                .AnyAsync(e => e.DocumentNumber == createDto.DocumentNumber || e.Email == createDto.Email);

            if (existingEmployee)
            {
                throw new InvalidOperationException("Employee with the same document number or email already exists.");
            }

            // Check if department exists
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == createDto.DepartmentId && d.IsActive);

            if (department == null)
            {
                throw new InvalidOperationException("Department not found or inactive.");
            }

            var employee = new Employee
            {
                FirstName = createDto.FirstName,
                LastName = createDto.LastName,
                DocumentNumber = createDto.DocumentNumber,
                Email = createDto.Email,
                Phone = createDto.Phone,
                Salary = createDto.Salary,
                HireDate = createDto.HireDate,
                Notes = createDto.Notes,
                DepartmentId = createDto.DepartmentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Reload with department info
            await _context.Entry(employee)
                .Reference(e => e.Department)
                .LoadAsync();

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DocumentNumber = employee.DocumentNumber,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                TerminationDate = employee.TerminationDate,
                IsActive = employee.IsActive,
                Notes = employee.Notes,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name,
                FullName = employee.FirstName + " " + employee.LastName,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }

        public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return null;

            // Check if document number or email already exists (excluding current employee)
            var existingEmployee = await _context.Employees
                .AnyAsync(e => e.Id != id && (e.DocumentNumber == updateDto.DocumentNumber || e.Email == updateDto.Email));

            if (existingEmployee)
            {
                throw new InvalidOperationException("Employee with the same document number or email already exists.");
            }

            // Check if department exists
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == updateDto.DepartmentId && d.IsActive);

            if (department == null)
            {
                throw new InvalidOperationException("Department not found or inactive.");
            }

            employee.FirstName = updateDto.FirstName;
            employee.LastName = updateDto.LastName;
            employee.DocumentNumber = updateDto.DocumentNumber;
            employee.Email = updateDto.Email;
            employee.Phone = updateDto.Phone;
            employee.Salary = updateDto.Salary;
            employee.HireDate = updateDto.HireDate;
            employee.TerminationDate = updateDto.TerminationDate;
            employee.Notes = updateDto.Notes;
            employee.DepartmentId = updateDto.DepartmentId;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Reload department info if changed
            if (employee.DepartmentId != updateDto.DepartmentId)
            {
                await _context.Entry(employee)
                    .Reference(e => e.Department)
                    .LoadAsync();
            }

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DocumentNumber = employee.DocumentNumber,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                TerminationDate = employee.TerminationDate,
                IsActive = employee.IsActive,
                Notes = employee.Notes,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name,
                FullName = employee.FirstName + " " + employee.LastName,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleEmployeeActiveStatusAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            employee.IsActive = !employee.IsActive;
            employee.UpdatedAt = DateTime.UtcNow;

            // Set termination date if deactivating
            if (!employee.IsActive && employee.TerminationDate == null)
            {
                employee.TerminationDate = DateTime.UtcNow;
            }
            // Clear termination date if reactivating
            else if (employee.IsActive)
            {
                employee.TerminationDate = null;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
