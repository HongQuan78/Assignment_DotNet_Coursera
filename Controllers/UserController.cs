using Assignment_Coursera.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_Coursera.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static readonly List<User> users =
        [
            new User
            {
                Id = 1,
                Name = "Alice",
                Email = "alice@example.com",
            },
            new User
            {
                Id = 2,
                Name = "Bob",
                Email = "bob@example.com",
            },
        ];

        // GET: api/user
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll()
        {
            return Ok(users);
        }

        // GET: api/user/1
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public ActionResult<User> Create(User newUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Trả về lỗi validation
            }

            // Kiểm tra email trùng
            if (users.Any(u => u.Email == newUser.Email))
            {
                return Conflict("Email already exists");
            }

            newUser.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
            users.Add(newUser);
            return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            // Kiểm tra email trùng (trừ chính user đang update)
            if (users.Any(u => u.Email == updatedUser.Email && u.Id != id))
            {
                return Conflict("Email already exists");
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return NoContent();
        }

        // DELETE: api/user/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            users.Remove(user);
            return NoContent();
        }
    }
}
