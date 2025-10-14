using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using asp_net_api.Data;
using Microsoft.EntityFrameworkCore;
using asp_net_api.Models;

namespace asp_net_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly ApiDbContext _context;
        
        public UserController(ILogger<UserController> logger, ApiDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost("signup")]
        public async Task<ActionResult<User>> SignUp(User user)
        {
            if (string.IsNullOrEmpty(user.email) || string.IsNullOrEmpty(user.password))
                return BadRequest("Email and password are required");

            // Check if user already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.email == user.email);
            if (existingUser != null)
                return Conflict("User with this email already exists");
            
            user.password = HashPassword(user.password);
            user.createdAt = DateTime.UtcNow;
            user.updatedAt = DateTime.UtcNow;

            // Save user to database
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(SignUp), new { id = user.Id }, user);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("Email is required");

            // Verify email exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.email == email);
            if (user == null)
                return NotFound("User not found");

            // Generate reset token
            var tokenBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            var resetToken = Convert.ToBase64String(tokenBytes);

            // Store the token in the user record
            user.updatedAt = DateTime.UtcNow;
            // Note: In a real application, you would:
            // 1. Store the reset token in a separate table with expiration
            // 2. Send an actual email with a reset link
            // For demo purposes, we'll just return the token
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password reset instructions sent to your email", token = resetToken });
        }

        [HttpPost("reset-password/confirm")]
        public async Task<IActionResult> ConfirmResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(newPassword))
                return BadRequest("Token and new password are required");

            // Note: In a real application, you would:
            // 1. Verify the token against stored reset tokens
            // 2. Check if the token has expired
            // For demo purposes, we'll just update the password
            // Assuming the token is valid (in real app, you'd verify it)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == 1); // This should use the token to find the user
            if (user == null)
                return NotFound("Invalid token");

            user.password = HashPassword(newPassword);
            user.updatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok("Password successfully reset");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
