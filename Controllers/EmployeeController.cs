using API_Project.Models;
using API_Project.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Employee>>GetAll()
        {
            return EmployeeServices.GetAll();
        }
        [HttpGet("{id}")]
        public ActionResult<Employee> Get(int id)
        {
            var employee = EmployeeServices.Get(id);
            if (employee == null)
            {
                return NotFound();
            }
            else
            {
                return employee;
            }
        }

        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            
                EmployeeServices.Add(employee);

                return CreatedAtAction(nameof(Create), new { id = employee.Id }, employee);
            
           
        }
        [HttpPut("{id}")]
        public ActionResult Update(int id, Employee employee)
        {

            if (id != employee.Id)
                return BadRequest(); 

            var exeEmployee = EmployeeServices.Get(id);
            if (exeEmployee is null)
                return NotFound();


            EmployeeServices.Update(employee);

            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            EmployeeServices.Delete(id);
            return NoContent();
        }

    }
}
