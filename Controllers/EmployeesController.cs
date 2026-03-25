using CrudApp.Data;
using CrudApp.Models;
using CrudApp.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext applicationDbContext;
 
        public EmployeesController(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees =  applicationDbContext.Employees.ToList();
            return Ok(allEmployees);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = applicationDbContext.Employees.SingleOrDefault(x => x.Id == id);
            if (employee == null) 
            {

                return NotFound("no employee to get");
            }

            return Ok(employee);
        }


        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto emp)
        {
            Employee employee = new Employee()
            {
                Name  = emp.Name,
                Email = emp.Email,
                Phone = emp.Phone,
                Salary = emp.Salary,
            };
            applicationDbContext.Employees.Add(employee);
            applicationDbContext.SaveChanges();
            return Ok(employee);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateEmpolyee(int id,UpdateEmployeeDto updateEmployee)
        {
            var employee = applicationDbContext.Employees.SingleOrDefault(x => x.Id == id);
            if (employee == null)
            {

                return NotFound("no employee to update");
            }

            employee.Name = updateEmployee.Name;
            employee.Email = updateEmployee.Email;
            employee.Phone = updateEmployee.Phone;
            employee.Salary = updateEmployee.Salary;

            applicationDbContext.SaveChanges();
            return Ok(employee);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteEmployee(int id) 
        {
            var employee = applicationDbContext.Employees.SingleOrDefault(x => x.Id == id);
            if (employee == null)
            {

                return NotFound("no employee to delete");
            }
            applicationDbContext.Employees.Remove(employee);
            applicationDbContext.SaveChanges();
            return Ok(employee);
        }
    }
}
