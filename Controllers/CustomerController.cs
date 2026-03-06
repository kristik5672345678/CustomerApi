using Dongauzer.Data;
using Dongauzer.Models;
using Dongauzer.Models.CustomerDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dongauzer.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class CustomerController : Microsoft.AspNetCore.Mvc.ControllerBase
    {
        AppDbContext db;
        public CustomerController(AppDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> Get()
        {
            try
            {
                var res = await db.Customers.ToListAsync();
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> Get(int id)
        {
            try
            {
                Customer? customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
                if (customer == null)
                    return NotFound();

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> Post(CustomerRequest customer)
        {
            try
            {
                if (customer == null)
                    return BadRequest();

                var newCustomer = new Customer
                {
                    Id = (await db.Customers.MaxAsync(c => (int?)c.Id) ?? 0) + 1,
                    Name = customer.Name,
                    Email = customer.Email,
                    Address = customer.Address
                };

                db.Customers.Add(newCustomer);
                await db.SaveChangesAsync();

                return Ok(newCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Customer? customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
                if (customer == null)
                    return NotFound();

                db.Customers.Remove(customer);
                await db.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody]CustomerRequest updatedCustomer)
        {
            try
            {
                if (updatedCustomer == null)
                    return BadRequest();

                Customer? customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
                if (customer == null)
                    return NotFound();

                customer.Name = updatedCustomer.Name;
                customer.Email = updatedCustomer.Email;
                customer.Address = updatedCustomer.Address;


                db.Update(customer);
                await db.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}