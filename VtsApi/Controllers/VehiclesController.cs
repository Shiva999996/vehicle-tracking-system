using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VtsApi.Data;
using VtsApi.Models;

namespace VtsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Vehicles ( search )
        [HttpGet]
        public async Task<ActionResult> GetVehicles(
            [FromQuery] string? keyword = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Vehicles
                .Include(v => v.User)
                .AsQueryable();

            //  Wild search across multiple fields
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(v =>
                    v.VehicleNumber.Contains(keyword) ||
                    v.VehicleType.Contains(keyword) ||
                    v.ChassisNumber.Contains(keyword) ||
                    v.EngineNumber.Contains(keyword) ||
                    v.MakeOfVehicle.Contains(keyword) ||
                    v.ModelNumber.Contains(keyword) ||
                    v.BodyType.Contains(keyword) ||
                    v.OrganisationName.Contains(keyword) ||
                    v.DeviceID.Contains(keyword)
                );
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var vehicles = await query
                .OrderBy(v => v.VehicleNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page,
                pageSize,
                totalPages,
                vehicles
            });
        }

        //  GET single vehicle by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Vehicle>> GetVehicle(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.User)
                .FirstOrDefaultAsync(v => v.VehicleID == id);

            if (vehicle == null)
                return NotFound(new { message = "Vehicle not found." });

            return Ok(vehicle);
        }

        //  POST - Create a new vehicle
        [HttpPost]
        public async Task<ActionResult<Vehicle>> CreateVehicle(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVehicle), new { id = vehicle.VehicleID }, vehicle);
        }

        //  PUT - Update vehicle by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, Vehicle vehicle)
        {
            if (id != vehicle.VehicleID)
                return BadRequest(new { message = "Vehicle ID mismatch." });

            _context.Entry(vehicle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehicleExists(id))
                    return NotFound(new { message = "Vehicle not found." });
                else
                    throw;
            }

            return NoContent();
        }

        //  DELETE - Remove a vehicle
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
                return NotFound(new { message = "Vehicle not found." });

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Vehicle deleted successfully." });
        }

        //Utility: Check if vehicle exists
        private bool VehicleExists(int id)
        {
            return _context.Vehicles.Any(e => e.VehicleID == id);
        }
    }
}
