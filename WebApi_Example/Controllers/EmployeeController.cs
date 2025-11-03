using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi_Example.Models;

namespace WebApi_Example.Controllers
{
    public class EmployeeController : ApiController
    {
        List<Employee>employees=new List<Employee>()
        {
            new Employee(){EmployeeId=1,EmployeeName="John Doe",Address="New York",Department="HR"},
            new Employee(){EmployeeId=2,EmployeeName="Jane Doe",Address="Los Angelese",Department="IT"},
            new Employee(){EmployeeId=3,EmployeeName="Bob Smith",Address="Chicago",Department="Finance"}
        };
        public IEnumerable<Employee> Get()
        {
            return employees;
        }
        // GET api/employee/5
        public IHttpActionResult GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }
        // POST api/employee

        public IHttpActionResult PostEmployee( Employee employee)
        {
            employees.Add(employee);
            return CreatedAtRoute("DefaultApi", new { id = employee.EmployeeId }, employee);
        }
        // PUT api/employee/5
        public IHttpActionResult PutEmployee(int id, Employee employee)
        {
            var emp = employees.FirstOrDefault(e => e.EmployeeId == id);
            if (emp == null)
            {
                return NotFound();
            }
            emp.EmployeeName = employee.EmployeeName;
            emp.Address = employee.Address;
            return Ok(emp);

        }
        // DELETE api/employee/5
        public IHttpActionResult DeleteEmployee(int id)
        {
            var employee = employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            employees.Remove(employee);
            return Ok();
        }
    }
}
