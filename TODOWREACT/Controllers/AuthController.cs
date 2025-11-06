using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TODOWREACT.Context;
using TODOWREACT.Dto;
using TODOWREACT.Models;

namespace TODOWREACT.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthController(AppDbContext context,IConfiguration configuration)
        {
            _context= context;  
            _configuration= configuration;
        }

        [HttpGet]
        public IActionResult GetUserInfo() 
        {
            var userName= User.Identity?.Name;

            return Ok(new { userName });
        
        }

        [HttpPost]
        public IActionResult Login([FromBody] UserDto userDto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.UserName == userDto.UserName && x.Password == userDto.Password);

            if (user == null)
            {
                return NotFound("User not found");
            }

            // Veritabanındaki gerçek kullanıcı bilgileriyle DTO oluştur
            var userInfo = new UserDto
            {
                UserId = user.Id,               // 🔥 Gerçek Id buraya geliyor
                UserName = user.UserName,
                Password = user.Password
            };

            // Token'ı doğru kullanıcıyla oluştur
            var token = GenerateToken(userInfo);

            return Ok(new
            {
                token
            });
        }


        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
        {
            try
            {
                var existingUser = _context.Users.FirstOrDefault(x => x.UserName == userDto.UserName);
                if (existingUser != null)
                {
                    return NotFound("Böyle bir kullanıcı zaten var");
                }

                var user = new User()
                {

                    UserName = userDto.UserName,
                    Password = userDto.Password
                };
                _context.Add(user);
                await _context.SaveChangesAsync();

                return Ok(user);

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }




           

           
        }


        private string GenerateToken(UserDto userDto)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.Name, userDto.UserName),
        new Claim(ClaimTypes.NameIdentifier, userDto.UserId.ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
