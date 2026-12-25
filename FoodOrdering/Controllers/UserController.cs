using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly IConfiguration config;

        public UserController(AppDbContext context, IConfiguration configuration)
        {
            db = context;
            config = configuration;
        }

        [HttpPost("signup")]
        public IActionResult Signup(SignupDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                return BadRequest(ResultHelper.Failure("Email and password are required"));
            }

            var oldUser = db.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (oldUser != null)
            {
                return BadRequest(ResultHelper.Failure("Email already registered"));
            }

            User user = new User();
            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            user.Mobile = dto.Mobile;

            db.Users.Add(user);
            db.SaveChanges();

            return Ok(ResultHelper.Success("Signup successful."));
        }

        [HttpPost("signin")]
        public IActionResult Signin(SigninDto dto)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null || string.IsNullOrEmpty(dto.Password)
                || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                return Unauthorized(ResultHelper.Failure("Invalid email or password"));
            }

            string token = CreateToken(user);
            return Ok(ResultHelper.Success(token));
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetProfile()
        {
            var user = GetLoggedInUser();
            if (user == null)
            {
                return NotFound(ResultHelper.Failure("User not found"));
            }

            // password is not sent back
            var data = new { user.Name, user.Email, user.Mobile };
            return Ok(ResultHelper.Success(data));
        }

        [Authorize]
        [HttpPut("mobile")]
        public IActionResult UpdateMobile(UpdateMobileDto dto)
        {
            var user = GetLoggedInUser();
            if (user == null)
            {
                return NotFound(ResultHelper.Failure("User not found"));
            }
            if (string.IsNullOrEmpty(dto.Mobile))
            {
                return BadRequest(ResultHelper.Failure("Mobile number is required"));
            }

            user.Mobile = dto.Mobile;
            db.SaveChanges();

            return Ok(ResultHelper.Success("Mobile updated."));
        }

        [Authorize]
        [HttpDelete]
        public IActionResult DeleteAccount()
        {
            var user = GetLoggedInUser();
            if (user == null)
            {
                return NotFound(ResultHelper.Failure("User not found"));
            }

            // delete orders of this user first, because of foreign key
            var orders = db.Orders.Where(o => o.Uid == user.Uid).ToList();
            foreach (var order in orders)
            {
                var details = db.OrderDetails.Where(d => d.Oid == order.Oid).ToList();
                db.OrderDetails.RemoveRange(details);
                db.SaveChanges();
                db.Orders.Remove(order);
                db.SaveChanges();
            }

            db.Users.Remove(user);
            db.SaveChanges();

            return Ok(ResultHelper.Success("Account deleted."));
        }

        private User GetLoggedInUser()
        {
            int uid = int.Parse(User.FindFirst("uid").Value);
            return db.Users.FirstOrDefault(u => u.Uid == uid);
        }

        private string CreateToken(User user)
        {
            var claims = new[] { new Claim("uid", user.Uid.ToString()) };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
