using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorCustomerCrud.Data;
using VendorCustomerCrud.Models;

namespace VendorCustomerCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly VendorCustomerDbContext _context;

        public CustomerController(VendorCustomerDbContext context)
        {
            _context = context;
        }

        // GET: api/Customer
        [HttpGet]
        public IActionResult Get()
        {
            var list = _context.Customers.AsNoTracking().ToList();
            return Ok(list);
        }

        // GET: api/Customer/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cust = _context.Customers.AsNoTracking().FirstOrDefault(c => c.Id == id);
            if (cust == null) return NotFound(new { message = $"Customer with ID {id} not found." });
            return Ok(cust);
        }

        // POST: api/Customer
        [HttpPost]
        public IActionResult Create([FromBody] Customer customer)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        // PUT: api/Customer/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer customer)
        {
            if (customer.Id != 0 && customer.Id != id)
                return BadRequest(new { message = "Id in URL and payload do not match." });

            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var existing = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (existing == null) return NotFound(new { message = $"Customer with ID {id} not found." });

            existing.Name = customer.Name;
            existing.Email = customer.Email;
            existing.Phone = customer.Phone;
            existing.Address = customer.Address;
            existing.DateOfBirth = customer.DateOfBirth;
            existing.RegistrationDate = customer.RegistrationDate;

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: api/Customer/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (existing == null) return NotFound(new { message = $"Customer with ID {id} not found." });

            _context.Customers.Remove(existing);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
