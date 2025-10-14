using asp_net_api.Data;
using asp_net_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace asp_net_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ILogger<SessionController> _logger;
        private readonly ApiDbContext _db; // ✅ Inject your DbContext

        public SessionController(ILogger<SessionController> logger, ApiDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        [HttpPost("signin")]
        public async Task<ActionResult<Session>> SignIn([FromBody] SignInRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Email and password are required");

            // ✅ Fetch user from DB
            var user = await _db.Users.FirstOrDefaultAsync(u => u.email == request.Email);
            if (user == null)
                return Unauthorized("Invalid email or password");

            // ✅ Hash the incoming password and compare with stored hash
            var incomingHash = HashPassword(request.Password);
            if (user.password != incomingHash) // <-- assuming column is PasswordHash
                return Unauthorized("Invalid email or password");

            // ✅ Create new session
            var session = new Session
            {
                token = GenerateSessionToken(),
                createdAt = DateTime.UtcNow,
                expiresAt = DateTime.UtcNow.AddDays(7),
                userId = user.Id
            };

            // ✅ Save session
            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();

            return Ok(session);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }



        [HttpPost("logout")]
        public async Task<IActionResult> LogOut([FromHeader(Name = "Authorization")] string token)
        {
            if (string.IsNullOrEmpty(token))
                return BadRequest("Authorization token is required");

            // ✅ Invalidate session in database
            var session = await _db.Sessions.FirstOrDefaultAsync(s => s.token == token);
            if (session == null)
                return NotFound("Session not found");

            _db.Sessions.Remove(session);
            await _db.SaveChangesAsync();

            return Ok("Logged out successfully");
        }

        private string GenerateSessionToken()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }

    public class SignInRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

   


    }
