using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedocDemoApp.Models;

namespace RedocDemoApp.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        // In-memory data store
        private static List<EmpDto> _emps = new List<EmpDto>
        {
            new EmpDto
            {
                Id = 1,
                Name = "John Doe",
                Email = "jhon@gmail.com",
                Phone = "01265451215",
                IsActive = true,
                JoinDate = DateTime.Now,
                Address = new List<AddressDto>
                {
                    new AddressDto
                    {
                        AddressLine1 = "123 Main St",
                        District = "New York",
                        Area = "NY"
                    }
                }
            }
        };

        [HttpGet]
        public IActionResult Get(int id)
        {
            var emp = _emps.FirstOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();
            return Ok(emp);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_emps);
        }

        [HttpPost]
        public IActionResult Create([FromBody] EmpDto emp)
        {
            emp.Id = _emps.Any() ? _emps.Max(e => e.Id) + 1 : 1;
            emp.JoinDate = DateTime.Now;
            emp.Address ??= new List<AddressDto>();
            _emps.Add(emp);
            return CreatedAtAction(nameof(Get), new { id = emp.Id }, emp);
        }

        [HttpPut]
        public IActionResult Update(int id, [FromBody] EmpDto emp)
        {
            var existing = _emps.FirstOrDefault(e => e.Id == id);
            if (existing == null)
                return NotFound();

            existing.Name = emp.Name;
            existing.Email = emp.Email;
            existing.Phone = emp.Phone;
            existing.IsActive = emp.IsActive;
            existing.Address = emp.Address ?? new List<AddressDto>();

            return Ok(existing);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var emp = _emps.FirstOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();

            _emps.Remove(emp);
            return Ok("Successfully deleted");
        }
    }
}
