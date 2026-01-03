using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        /// <remarks>
        /// Retrieves a list of all users in the system.
        /// </remarks>
        /// <returns>A list of all users</returns>
        /// <response code="200">Returns the list of users</response>
        /// <response code="500">Internal server error</response>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<User>), 200)]
        [ProducesResponseType(500)]
        public ActionResult GetAllUsers()
        {
            var users = _userService.getAllUsers();
            return Ok(users);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        /// <remarks>
        /// Retrieves a specific user by their unique identifier.
        /// </remarks>
        /// <param name="id">The unique identifier of the user</param>
        /// <returns>The requested user</returns>
        /// <response code="200">Returns the user</response>
        /// <response code="404">User not found</response>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(404)]
        public ActionResult GetUser(int id)
        {
            var user = _userService.getUserById(id);
            return Ok(user);
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <remarks>
        /// Creates a new user with the provided information.
        /// </remarks>
        /// <param name="user">The user object containing the user details</param>
        /// <returns>The newly created user</returns>
        /// <response code="201">User created successfully</response>
        /// <response code="400">Invalid user data</response>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), 201)]
        [ProducesResponseType(400)]
        public ActionResult CreateUser([FromBody] User user)
        {
            var createdUser = _userService.createUser(user);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <remarks>
        /// Updates an existing user's information by their unique identifier.
        /// </remarks>
        /// <param name="id">The unique identifier of the user to update</param>
        /// <param name="user">The user object with updated information</param>
        /// <returns>The updated user</returns>
        /// <response code="200">User updated successfully</response>
        /// <response code="404">User not found</response>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), 200)]
        [ProducesResponseType(404)]
        public ActionResult UpdateUser(int id, [FromBody] User user)
        {
            var updatedUser = _userService.updateUser(id, user);
            return Ok(updatedUser);
        }

        /// <summary>
        /// Delete a user
        /// </summary>
        /// <remarks>
        /// Deletes a user from the system by their unique identifier.
        /// </remarks>
        /// <param name="id">The unique identifier of the user to delete</param>
        /// <returns>No content on success</returns>
        /// <response code="204">User deleted successfully</response>
        /// <response code="404">User not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public ActionResult DeleteUser(int id)
        {
            var result = _userService.deleteUser(id);
            if (result)
                return NoContent();
            else
                return NotFound();
        }
    }
}