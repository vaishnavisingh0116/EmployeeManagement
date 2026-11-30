using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees=new ()
        {
            new Employee
            {
                Id=1,
                Name="VAISHNAVI",
                Department="IT",
                Desgination="STUDENT",
                Salary=1000000
            },
            new Employee
            {
                Id=2,
                Name="VIVEK",
                Department="IT",
                Desgination="STUDENT",
                Salary=1000000
            },
            new Employee
            {
                Id=3,
                Name="HARSHIT",
                Department="IT",
                Desgination="STUDENT",
                Salary=1000000
            }
            
        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }
        [HttpGet("id")]
        public ActionResult<List<Employee>> GetEmployeesById(int id)
        {
            var employee=employees.FirstOrDefault(t=>t.Id==id);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(employees);
        }
    }
}