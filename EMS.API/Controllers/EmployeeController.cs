using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [ApiController]
    // Base URL for every action below: /api/Employee  ([controller] = class name without "Controller").
    // Each action adds only its own part, e.g. [HttpGet("{id:int}")] -> /api/Employee/5
    // ":int" means the id must be a number, so "byname" is never mistaken for an id.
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


        //100 Indian Employees (Id 1 to 100) 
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
            new Employee { Id = 10, Name = "Pooja Nair", Position = "Marketing Specialist", Salary = "₹75000" },
new Employee { Id = 11, Name = "Arjun Iyer", Position = "Cloud Architect", Salary = "₹190000" },
            new Employee { Id = 12, Name = "Meera Shetty", Position = "Scrum Master", Salary = "₹105000" },
            new Employee { Id = 13, Name = "Harish Pandey", Position = "Security Analyst", Salary = "₹106000" },
            new Employee { Id = 14, Name = "Bhavana Menon", Position = "Project Manager", Salary = "₹136000" },
            new Employee { Id = 15, Name = "Abhishek Saxena", Position = "DevOps Engineer", Salary = "₹113000" },
            new Employee { Id = 16, Name = "Megha Thakur", Position = "HR Manager", Salary = "₹105000" },
            new Employee { Id = 17, Name = "Vivek Pillai", Position = "Team Lead", Salary = "₹134000" },
            new Employee { Id = 18, Name = "Harini Bhat", Position = "Technical Writer", Salary = "₹65000" },
            new Employee { Id = 19, Name = "Srinivas Mehta", Position = "Accountant", Salary = "₹55000" },
            new Employee { Id = 20, Name = "Kavya Naidu", Position = "Software Engineer", Salary = "₹82000" },
            new Employee { Id = 21, Name = "Nikhil Sinha", Position = "Business Analyst", Salary = "₹98000" },
            new Employee { Id = 22, Name = "Shreya Gupta", Position = "Data Scientist", Salary = "₹122000" },
            new Employee { Id = 23, Name = "Prakash Banerjee", Position = "Full Stack Developer", Salary = "₹94000" },
            new Employee { Id = 24, Name = "Tanvi Das", Position = "Database Administrator", Salary = "₹84000" },
            new Employee { Id = 25, Name = "Naveen Desai", Position = "Support Engineer", Salary = "₹53000" },
            new Employee { Id = 26, Name = "Jyoti Chatterjee", Position = "Sales Executive", Salary = "₹57000" },
            new Employee { Id = 27, Name = "Dinesh Ghosh", Position = "Senior Software Engineer", Salary = "₹115000" },
            new Employee { Id = 28, Name = "Asha Bose", Position = "UI/UX Designer", Salary = "₹82000" },
            new Employee { Id = 29, Name = "Rohit Mishra", Position = "Quality Analyst", Salary = "₹57000" },
            new Employee { Id = 30, Name = "Ritu Chauhan", Position = "Marketing Specialist", Salary = "₹78000" },
            new Employee { Id = 31, Name = "Ajay Malhotra", Position = "Cloud Architect", Salary = "₹165000" },
            new Employee { Id = 32, Name = "Sunita Hegde", Position = "Scrum Master", Salary = "₹101000" },
            new Employee { Id = 33, Name = "Rajesh Rao", Position = "Security Analyst", Salary = "₹102000" },
            new Employee { Id = 34, Name = "Sowmya Kulkarni", Position = "Project Manager", Salary = "₹138000" },
            new Employee { Id = 35, Name = "Sunil Jain", Position = "DevOps Engineer", Salary = "₹109000" },
            new Employee { Id = 36, Name = "Komal Chopra", Position = "HR Manager", Salary = "₹91000" },
            new Employee { Id = 37, Name = "Suresh Yadav", Position = "Team Lead", Salary = "₹136000" },
            new Employee { Id = 38, Name = "Swati Reddy", Position = "Technical Writer", Salary = "₹70000" },
            new Employee { Id = 39, Name = "Gaurav Agarwal", Position = "Accountant", Salary = "₹60000" },
            new Employee { Id = 40, Name = "Ishita Krishnan", Position = "Software Engineer", Salary = "₹94000" },
            new Employee { Id = 41, Name = "Mahesh Gupta", Position = "Business Analyst", Salary = "₹84000" },
            new Employee { Id = 42, Name = "Lavanya Banerjee", Position = "Data Scientist", Salary = "₹106000" },
            new Employee { Id = 43, Name = "Ramesh Das", Position = "Full Stack Developer", Salary = "₹90000" },
            new Employee { Id = 44, Name = "Shalini Desai", Position = "Database Administrator", Salary = "₹96000" },
            new Employee { Id = 45, Name = "Mohit Chatterjee", Position = "Support Engineer", Salary = "₹41000" },
            new Employee { Id = 46, Name = "Lakshmi Ghosh", Position = "Sales Executive", Salary = "₹41000" },
            new Employee { Id = 47, Name = "Deepak Bose", Position = "Senior Software Engineer", Salary = "₹117000" },
            new Employee { Id = 48, Name = "Pallavi Mishra", Position = "UI/UX Designer", Salary = "₹68000" },
            new Employee { Id = 49, Name = "Varun Chauhan", Position = "Quality Analyst", Salary = "₹62000" },
            new Employee { Id = 50, Name = "Geeta Malhotra", Position = "Marketing Specialist", Salary = "₹64000" },
            new Employee { Id = 51, Name = "Kiran Hegde", Position = "Cloud Architect", Salary = "₹140000" },
            new Employee { Id = 52, Name = "Madhuri Rao", Position = "Scrum Master", Salary = "₹97000" },
            new Employee { Id = 53, Name = "Yash Kulkarni", Position = "Security Analyst", Salary = "₹98000" },
            new Employee { Id = 54, Name = "Divya Jain", Position = "Project Manager", Salary = "₹140000" },
            new Employee { Id = 55, Name = "Sanjay Chopra", Position = "DevOps Engineer", Salary = "₹105000" },
            new Employee { Id = 56, Name = "Nandini Yadav", Position = "HR Manager", Salary = "₹103000" },
            new Employee { Id = 57, Name = "Tarun Reddy", Position = "Team Lead", Salary = "₹138000" },
            new Employee { Id = 58, Name = "Revathi Agarwal", Position = "Technical Writer", Salary = "₹54000" },
            new Employee { Id = 59, Name = "Ashok Krishnan", Position = "Accountant", Salary = "₹65000" },
            new Employee { Id = 60, Name = "Anusha Iyer", Position = "Software Engineer", Salary = "₹80000" },
            new Employee { Id = 61, Name = "Akash Shetty", Position = "Business Analyst", Salary = "₹96000" },
            new Employee { Id = 62, Name = "Radhika Pandey", Position = "Data Scientist", Salary = "₹126000" },
            new Employee { Id = 63, Name = "Manoj Menon", Position = "Full Stack Developer", Salary = "₹86000" },
            new Employee { Id = 64, Name = "Aishwarya Saxena", Position = "Database Administrator", Salary = "₹82000" },
            new Employee { Id = 65, Name = "Venkat Thakur", Position = "Support Engineer", Salary = "₹45000" },
            new Employee { Id = 66, Name = "Keerthi Pillai", Position = "Sales Executive", Salary = "₹46000" },
            new Employee { Id = 67, Name = "Siddharth Bhat", Position = "Senior Software Engineer", Salary = "₹119000" },
            new Employee { Id = 68, Name = "Preeti Mehta", Position = "UI/UX Designer", Salary = "₹80000" },
            new Employee { Id = 69, Name = "Ankit Naidu", Position = "Quality Analyst", Salary = "₹67000" },
            new Employee { Id = 70, Name = "Pavithra Sinha", Position = "Marketing Specialist", Salary = "₹76000" },
            new Employee { Id = 71, Name = "Arjun Rao", Position = "Cloud Architect", Salary = "₹166000" },
            new Employee { Id = 72, Name = "Meera Kulkarni", Position = "Scrum Master", Salary = "₹124000" },
            new Employee { Id = 73, Name = "Harish Jain", Position = "Security Analyst", Salary = "₹94000" },
            new Employee { Id = 74, Name = "Bhavana Chopra", Position = "Project Manager", Salary = "₹142000" },
            new Employee { Id = 75, Name = "Abhishek Yadav", Position = "DevOps Engineer", Salary = "₹101000" },
            new Employee { Id = 76, Name = "Megha Reddy", Position = "HR Manager", Salary = "₹89000" },
            new Employee { Id = 77, Name = "Vivek Agarwal", Position = "Team Lead", Salary = "₹140000" },
            new Employee { Id = 78, Name = "Harini Krishnan", Position = "Technical Writer", Salary = "₹59000" },
            new Employee { Id = 79, Name = "Srinivas Iyer", Position = "Accountant", Salary = "₹49000" },
            new Employee { Id = 80, Name = "Kavya Shetty", Position = "Software Engineer", Salary = "₹92000" },
            new Employee { Id = 81, Name = "Nikhil Pandey", Position = "Business Analyst", Salary = "₹82000" },
            new Employee { Id = 82, Name = "Shreya Menon", Position = "Data Scientist", Salary = "₹110000" },
            new Employee { Id = 83, Name = "Prakash Saxena", Position = "Full Stack Developer", Salary = "₹82000" },
            new Employee { Id = 84, Name = "Tanvi Thakur", Position = "Database Administrator", Salary = "₹94000" },
            new Employee { Id = 85, Name = "Naveen Pillai", Position = "Support Engineer", Salary = "₹49000" },
            new Employee { Id = 86, Name = "Jyoti Bhat", Position = "Sales Executive", Salary = "₹51000" },
            new Employee { Id = 87, Name = "Dinesh Mehta", Position = "Senior Software Engineer", Salary = "₹121000" },
            new Employee { Id = 88, Name = "Asha Naidu", Position = "UI/UX Designer", Salary = "₹66000" },
            new Employee { Id = 89, Name = "Rohit Sinha", Position = "Quality Analyst", Salary = "₹72000" },
            new Employee { Id = 90, Name = "Ritu Gupta", Position = "Marketing Specialist", Salary = "₹62000" },
            new Employee { Id = 91, Name = "Ajay Banerjee", Position = "Cloud Architect", Salary = "₹141000" },
            new Employee { Id = 92, Name = "Sunita Das", Position = "Scrum Master", Salary = "₹120000" },
            new Employee { Id = 93, Name = "Rajesh Desai", Position = "Security Analyst", Salary = "₹90000" },
            new Employee { Id = 94, Name = "Sowmya Chatterjee", Position = "Project Manager", Salary = "₹144000" },
            new Employee { Id = 95, Name = "Sunil Ghosh", Position = "DevOps Engineer", Salary = "₹97000" },
            new Employee { Id = 96, Name = "Komal Bose", Position = "HR Manager", Salary = "₹101000" },
            new Employee { Id = 97, Name = "Suresh Mishra", Position = "Team Lead", Salary = "₹142000" },
            new Employee { Id = 98, Name = "Swati Chauhan", Position = "Technical Writer", Salary = "₹64000" },
            new Employee { Id = 99, Name = "Gaurav Malhotra", Position = "Accountant", Salary = "₹54000" },
            new Employee { Id = 100, Name = "Ishita Hegde", Position = "Software Engineer", Salary = "₹78000" }
        };

        //No parameters - returns every employee
        [HttpGet]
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
        [HttpGet("{id:int}")]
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

        [HttpGet("{id:int}/{position}")]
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
        [HttpGet("byname")]
        // Many employees can have the same name or position, so the next four
        // searches return a LIST of every match (Where + ToList), not just the first one.
        public IActionResult GetEmployeeByName([FromQuery] string name)
        {
            var matches = employees
                .Where(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (matches.Count == 0)
            {
                return NotFound();
            }
            return Ok(matches);
        }
        //TwoFromQuery

        [HttpGet("bynameandposition")]
        public IActionResult GetEmployeeByNameAndPosition([FromQuery] string name, [FromQuery] string position)
        {
            var matches = employees
                .Where(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                            e.Position.Equals(position, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (matches.Count == 0)
            {
                return NotFound();
            }
            return Ok(matches);
        }


        //SingleFromHeader
        [HttpGet("byposition")]
        public IActionResult GetEmployeeByPosition([FromHeader] string position)
        {
            var matches = employees
                .Where(e => e.Position.Equals(position, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (matches.Count == 0)
            {
                return NotFound();
            }
            return Ok(matches);
        }

        //TwoFromHeader
        [HttpGet("bypositionandsalary")]
        public IActionResult GetEmployeeByPositionAndSalary([FromHeader] string position, [FromHeader] string salary)
        {
            // Browsers cannot send "₹" in a header, so compare salaries without the ₹ symbol.
            // "₹100000" -> "100000"
            var matches = employees
                .Where(e => e.Position.Equals(position, StringComparison.OrdinalIgnoreCase) &&
                            e.Salary.Replace("₹", "") == salary.Replace("₹", ""))
                .ToList();
            if (matches.Count == 0)
            {
                return NotFound();
            }
            return Ok(matches);
        }

        //1.FromRoute + 1.FromQuery + 1.FromHeader
        [HttpGet("{id:int}/details")]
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
        [HttpPost]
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
        [HttpPut("{id:int}")]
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
        [HttpPatch("{id:int}")]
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
        [HttpDelete("{id:int}")]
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
