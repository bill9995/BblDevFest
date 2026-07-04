using BblDevFest.Interfaces;
using BblDevFest.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BblDevFest.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<List<User>> GetAllUsers()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{userId}")]
        public ActionResult<User> GetUser([FromRoute] long userId)
        {
            var user = _userService.GetUserById(userId);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User user)
        {
            var createdUser = _userService.CreateUser(user);
            return CreatedAtAction(nameof(GetUser), new { userId = createdUser.Id }, createdUser);
        }

        [HttpPut("{userId}")]
        public IActionResult UpdateUser(long userId, [FromBody] User user)
        {
            var updatedUser = _userService.UpdateUser(userId, user);
            if (updatedUser == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpDelete("{userId}")]
        public IActionResult DeleteUser(long userId)
        {
            var isDeleted = _userService.DeleteUser(userId);
            if (!isDeleted)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
