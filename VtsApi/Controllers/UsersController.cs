using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VtsApi.Data;
using VtsApi.Models;

namespace VtsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // Get all users (with their vehicles)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users
                                 .Include(u => u.Vehicles)
                                 .ToListAsync();
        }

        // Get user by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users
                                     .Include(u => u.Vehicles)
                                     .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)
                return NotFound();

            return user;
        }

        // Create new user
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("User data is missing");

            // Ensure vehicles list exists
            user.Vehicles ??= new List<Vehicle>();

            // Minimal required validation
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest("Name and Password are required");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserID }, user);
        }

        //  Update user
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            if (id != user.UserID)
                return BadRequest("User ID mismatch");

            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
                return NotFound();

            existingUser.Name = user.Name;
            existingUser.Password = user.Password;
            existingUser.MobileNumber = user.MobileNumber;
            existingUser.Organization = user.Organization;
            existingUser.Address = user.Address;
            existingUser.Email = user.Email;
            existingUser.Location = user.Location;
            existingUser.PhotoPath = user.PhotoPath;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Delete user (also delete vehicles)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users
                                     .Include(u => u.Vehicles)
                                     .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)
                return NotFound();

            if (user.Vehicles != null && user.Vehicles.Count > 0)
                _context.Vehicles.RemoveRange(user.Vehicles);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
