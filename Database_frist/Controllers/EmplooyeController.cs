using Microsoft.AspNetCore.Mvc;

namespace Database_frist.Controllers
{
    using Database_frist.Models;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // INSERT
        [HttpPost]
        public IActionResult Insert(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok(employee);
        }

        // VIEW DATA
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Employees.ToList());
        }

        [HttpDelete]
        public IActionResult DeleteById([FromQuery] int id)
        {

            Employee em = _context.Employees.Find(id);

            if(em !=null)
            _context.Employees.Remove(em);

            _context.SaveChanges();

            return Ok("Data deleted Succssecfully");
        }


        [HttpPut]
        public IActionResult  Update( [FromBody] Employee emp)
        {    
            if(emp != null)
            _context.Update(emp);
            _context.SaveChanges();

            return Ok("data is Updated");
        }
    }

}
