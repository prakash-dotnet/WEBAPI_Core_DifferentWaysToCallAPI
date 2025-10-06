using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI_Core_DifferentWaysToCallAPI.Models;

namespace WEBAPI_Core_DifferentWaysToCallAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        // 1️. [FromQuery] - Read from URL query parameters
        // Example: GET /api/employee/getbyquery?id=10&name=John
        [HttpGet("getbyquery")]
        public IActionResult GetEmployeeByQuery([FromQuery] int id, [FromQuery] string name)
        {
            return Ok($"Employee Id: {id}, Name: {name}");
        }

        // 2️. [FromRoute] - Read from route parameters
        // Example: GET /api/employee/getbyroute/10/John
        [HttpGet("getbyroute/{id}/{name}")]
        public IActionResult GetEmployeeByRoute([FromRoute] int id, [FromRoute] string name)
        {
            return Ok($"Employee Id: {id}, Name: {name}");
        }

        // 3️. [FromBody] - Read from request body (usually JSON in POST)
        // Example: POST /api/employee/add
        // Body: { "id": 10, "name": "John", "salary": 50000 }
        [HttpPost("add")]
        public IActionResult AddEmployee([FromBody] Employee emp)
        {
            return Ok($"Added Employee Id: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
        }
    }
}
