//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace RequestParameters.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Mvc;
using RequestParameters.Model;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Sample in-memory data
    private static List<User> users = new List<User>
    {
        new User { Id = 1, Username = "Alice", City = "Hyderabad", Age = 25 },
        new User { Id = 2, Username = "Bob", City = "Delhi", Age = 30 }
    };

    // Route Parameter example
    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound("User not found");
        return Ok(user);
    }

    // Query Parameter example
    [HttpGet("search")]
    public IActionResult SearchUsers([FromQuery] string city, [FromQuery] int age)
    {
        var result = users.Where(u => u.City == city && u.Age == age).ToList();
        return Ok(result);
    }

    // Body Parameter example
    [HttpPost("register")]
    public IActionResult RegisterUser([FromBody] User newUser)
    {
        newUser.Id = users.Count + 1;
        users.Add(newUser);
        return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
    }
}
