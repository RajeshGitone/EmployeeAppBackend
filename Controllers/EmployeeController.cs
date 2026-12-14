using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TestforMemory.Data;
using TestforMemory.Model;

namespace TestforMemory.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        //[HttpGet]
        //[Authorize(Roles = "Admin,User")]
        //public async Task<IActionResult> GetAllEmployees()
        //{
        //    var employees = await _context.Employees.ToListAsync();
        //    return Ok(employees);
        //}

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            IQueryable<Employee> query = _context.Employees;

            // Admin → ellathayum paakalam
            // User → avanga data mattum
            if (role != "Admin")
            {
                var userId = await _context.Users
                    .Where(u => u.Username == username)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();

                query = query.Where(e => e.UserId == userId);
            }

            var employees = await query.ToListAsync();
            return Ok(employees);
        }

        //[HttpGet("{id}")]
        //[Authorize(Roles = "Admin,User")]
        //public async Task<IActionResult> GetEmployeeById(int id)
        //{
        //    var employee = await _context.Employees.FindAsync(id);
        //    if (employee == null) return NotFound($"Employee with Id {id} not found");
        //    return Ok(employee);
        //}

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound($"Employee with Id {id} not found");

            // User → avanga data mattum
            if (role != "Admin")
            {
                var userId = await _context.Users
                    .Where(u => u.Username == username)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();

                if (employee.UserId != userId)
                    return Forbid("You are not allowed to view this employee");
            }

            return Ok(employee);
        }

        //[HttpPost]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        //{
        //    if (employee == null) return BadRequest("Employee data is null");
        //    _context.Employees.Add(employee);
        //    await _context.SaveChangesAsync();
        //    return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        //}

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (employee == null)
                return BadRequest("Employee data is null");

            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var userId = await _context.Users
                .Where(u => u.Username == username)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            employee.UserId = userId;  // Creator ah set pannu

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        //{
        //    if (id != employee.Id) return BadRequest("Id mismatch");
        //    var existing = await _context.Employees.FindAsync(id);
        //    if (existing == null) return NotFound($"Employee with Id {id} not found");

        //    existing.Name = employee.Name;
        //    existing.Department = employee.Department;
        //    existing.Salary = employee.Salary;
        //    existing.JoiningDate = employee.JoiningDate;
        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}

        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        //{
        //    if (id != employee.Id)
        //        return BadRequest("Id mismatch");

        //    var existing = await _context.Employees.FindAsync(id);
        //    if (existing == null)
        //        return NotFound($"Employee with Id {id} not found");

        //    // Admin ellathayum update pannalam, aana User avanga data mattum
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    if (role != "Admin")
        //    {
        //        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        //        var userId = await _context.Users
        //            .Where(u => u.Username == username)
        //            .Select(u => u.Id)
        //            .FirstOrDefaultAsync();

        //        if (existing.UserId != userId)
        //            return Forbid("You are not allowed to update this employee");
        //    }

        //    existing.Name = employee.Name;
        //    existing.Department = employee.Department;
        //    existing.Salary = employee.Salary;
        //    existing.JoiningDate = employee.JoiningDate;

        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]  // Admin + User rendu perum
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
                return BadRequest("Id mismatch");

            var existing = await _context.Employees.FindAsync(id);
            if (existing == null)
                return NotFound($"Employee with Id {id} not found");

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            // Admin illa na → ownership check
            if (role != "Admin")
            {
                var userId = await _context.Users
                    .Where(u => u.Username == username)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();

                Console.WriteLine($"DEBUG: role={role}, username={username}, userId={userId}, existing.UserId={existing.UserId}");

                if (existing.UserId != userId)
                    return Forbid("You are not allowed to update this employee");
            }

            // Update pannunga
            existing.Name = employee.Name;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;
            existing.JoiningDate = employee.JoiningDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            // Step 1: Get employee by Id
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound($"Employee with Id {id} not found");
            }

            // Step 2: Get logged-in user's role
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            // Step 3: If user is not Admin, check ownership
            if (role != "Admin")
            {
                var username = User.FindFirst(ClaimTypes.Name)?.Value;

                var userId = await _context.Users
                    .Where(u => u.Username == username)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();

                // Check employee belongs to logged-in user
                if (employee.UserId != userId)
                {
                    return Forbid();
                }
            }

            // Step 4: Delete employee
            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
