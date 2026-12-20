using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        // See here my Requirement is needs to cover all below 
        //1.fromroute 2.fromheader 3.fromquery 4.frombody 5.httpget 6.httppost 7.httpput 8.httppatch 9.httpdelete
        //onemethod of 2 fromroute //one method of 2 fromqueryparam 3.fromparam & fromqueryparam
        //onemehtod of  fromheaders parameter // 
        //Now give me


        // prepare some employees 

        public EmployeeController()
        {
        }


        //Give me 10 Indian Employees 
        private List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Amit Sharma", Position = "Software Engineer", Salary = "₹80000" },
            new Employee { Id = 2, Name = "Priya Singh", Position = "Project Manager", Salary = "₹120000" },
            new Employee { Id = 3, Name = "Ravi Kumar", Position = "Business Analyst", Salary = "₹90000" },
            new Employee { Id = 4, Name = "Sneha Patel", Position = "UI/UX Designer", Salary = "₹70000" },
            new Employee { Id = 5, Name = "Vikram Joshi", Position = "DevOps Engineer", Salary = "₹95000" },
            new Employee { Id = 6, Name = "Anjali Mehta", Position = "Data Scientist", Salary = "₹110000" },
            new Employee { Id = 7, Name = "Rahul Verma", Position = "Quality Analyst", Salary = "₹65000" },
            new Employee { Id = 8, Name = "Neha Reddy", Position = "HR Manager", Salary = "₹100000" },
            new Employee { Id = 9, Name = "Karan Kapoor", Position = "Full Stack Developer", Salary = "₹85000" },
            new Employee { Id = 10, Name = "Pooja Nair", Position = "Marketing Specialist", Salary = "₹75000" }
        };

        //No parameters - returns every employee
        [HttpGet("api/employees")]
        public IActionResult GetAllEmployees()
        {
            return Ok(employees);
        }

        /// <summary>
        /// Gets the employee with the specified identifier.
        /// </summary>
        /// <param name="id">The employee identifier.</param>
        /// <returns>The employee when found; otherwise, a not-found response.</returns>

        //Give httpverb along with route
        [HttpGet("api/employees/{id}")]
        public IActionResult GetEmployeeById([FromRoute] int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        //TwoFromRoute
        /// <summary>
        /// For getting employee by id and position 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="position"></param>
        /// <returns></returns>

        [HttpGet("api/employees/{id}/{position}")]
        public IActionResult GetEmployeeByIdAndPosition([FromRoute] int id, [FromRoute] string position)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id && e.Position.Equals(position, StringComparison.OrdinalIgnoreCase));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        //SingleFromQuery
        //DelclareRoute
        [HttpGet("api/employees/byname")]
        public IActionResult GetEmployeeByName([FromQuery] string name)
        {
            var employee = employees.FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }
        //TwoFromQuery

        [HttpGet("api/employees/bynameandposition")]
        public IActionResult GetEmployeeByNameAndPosition([FromQuery] string name, [FromQuery] string position)
        {
            var employee = employees.FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && e.Position.Equals(position, StringComparison.OrdinalIgnoreCase));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        //SingleFromHeader
        [HttpGet("api/employees/byposition")]
        public IActionResult GetEmployeeByPosition([FromHeader] string position)
        {
            var employee = employees.FirstOrDefault(e => e.Position.Equals(position, StringComparison.OrdinalIgnoreCase));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        //TwoFromHeader
        [HttpGet("api/employees/bypositionandsalary")]
        public IActionResult GetEmployeeByPositionAndSalary([FromHeader] string position, [FromHeader] string salary)
        {
            // Browsers cannot send "₹" in a header, so compare salaries without the ₹ symbol.
            // "₹100000" -> "100000"
            var employee = employees.FirstOrDefault(e =>
                e.Position.Equals(position, StringComparison.OrdinalIgnoreCase) &&
                e.Salary.Replace("₹", "") == salary.Replace("₹", ""));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        //1.FromRoute + 1.FromQuery + 1.FromHeader
        [HttpGet("api/employees/{id}/details")]
        public IActionResult GetEmployeeByIdNameAndPosition([FromRoute] int id, [FromQuery] string name, [FromHeader] string position)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id && e.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && e.Position.Equals(position, StringComparison.OrdinalIgnoreCase));
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        //SingleFromBody
        [HttpPost("api/employees")]
        public IActionResult CreateEmployee([FromBody] Employee newEmployee)
        {
            if (newEmployee == null)
            {
                return BadRequest();
            }
            newEmployee.Id = employees.Max(e => e.Id) + 1; // Generate a new Id
            employees.Add(newEmployee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = newEmployee.Id }, newEmployee);
        }



        //SingleFromBody + 1.FromRoute 
        //Update
        [HttpPut("api/employees/{id}")]
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee updatedEmployee)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            employee.Name = updatedEmployee.Name;
            employee.Position = updatedEmployee.Position;
            employee.Salary = updatedEmployee.Salary;
            return NoContent();
        }


        //SingleFromBody + 1.FromRoute 
        //Patch
        [HttpPatch("api/employees/{id}")]
        public IActionResult PatchEmployee([FromRoute] int id, [FromBody] Employee updatedEmployee)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(updatedEmployee.Name))
            {
                employee.Name = updatedEmployee.Name;
            }
            if (!string.IsNullOrEmpty(updatedEmployee.Position))
            {
                employee.Position = updatedEmployee.Position;
            }
            if (!string.IsNullOrEmpty(updatedEmployee.Salary))
            {
                employee.Salary = updatedEmployee.Salary;
            }
            return NoContent();
        }

        //SingleFromRoute + 1.FromID
        //Delete
        [HttpDelete("api/employees/{id}")]
        public IActionResult DeleteEmployee([FromRoute] int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            employees.Remove(employee);
            return NoContent();
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Salary { get; set; }
    }
}
