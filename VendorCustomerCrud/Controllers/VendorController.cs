using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorCustomerCrud.Data;
using VendorCustomerCrud.Models;

namespace VendorCustomerCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {
        private readonly VendorCustomerDbContext _context;

        public VendorController(VendorCustomerDbContext context)
        {
            _context = context;
        }

        // GET: api/Vendor
        [HttpGet]
        public IActionResult Get()
        {
            var list = _context.Vendors.AsNoTracking().ToList();
            return Ok(list);
        }

        // GET: api/Vendor/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var vendor = _context.Vendors.AsNoTracking().FirstOrDefault(v => v.Id == id);
            if (vendor == null) return NotFound(new { message = $"Vendor with ID {id} not found." });
            return Ok(vendor);
        }

        // POST: api/Vendor
        [HttpPost]
        public IActionResult Create([FromBody] Vendor vendor)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            _context.Vendors.Add(vendor);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
        }

        // PUT: api/Vendor/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Vendor vendor)
        {
            if (vendor.Id != 0 && vendor.Id != id)
                return BadRequest(new { message = "Id in URL and payload do not match." });

            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var existing = _context.Vendors.FirstOrDefault(v => v.Id == id);
            if (existing == null) return NotFound(new { message = $"Vendor with ID {id} not found." });

            existing.Name = vendor.Name;
            existing.Company = vendor.Company;
            existing.Email = vendor.Email;
            existing.Phone = vendor.Phone;
            existing.Address = vendor.Address;
            existing.DateOfRegistration = vendor.DateOfRegistration;

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: api/Vendor/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Vendors.FirstOrDefault(v => v.Id == id);
            if (existing == null) return NotFound(new { message = $"Vendor with ID {id} not found." });

            _context.Vendors.Remove(existing);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
