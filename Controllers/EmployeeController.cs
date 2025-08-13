using JWTWebApis.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;

namespace JWTWebApis.Controllers
{
    [Route("api/[controller]")]
   // [ApiController]
    public class EmployeeController : ControllerBase
    {
        JwttokenDbContext context;
        private readonly IConfiguration configuration;
        public EmployeeController(IConfiguration configuration)
        {
            context = new JwttokenDbContext();
            this.configuration = configuration;
        }

        [HttpPost]
        [Route("api/login")]
        public IActionResult Login(Tblemployee employee)
        {
            Tblemployee emp = context.Tblemployees.ToList().FirstOrDefault(e => e.EmployeeCode.Equals(employee.EmployeeCode) & e.Password.Equals(employee.Password));
            if (emp != null)
            {
                var authclaims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Name,emp.EmployeeCode),
                    new Claim(ClaimTypes.Email,emp.EmployeeCode),
                    new Claim(ClaimTypes.MobilePhone,emp.EmployeeId.ToString())
                };
                var token = GetToken(authclaims);
                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo

                });
            }
            return Unauthorized();
        }

        [NonAction]
        public JwtSecurityToken GetToken(List<Claim>authclaims)
        {
            var authsignkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]));
            var token = new JwtSecurityToken(

                issuer: configuration["JWT:ValidIssuer"],
                audience: configuration["JWT:ValidAudience"],
                expires:DateTime.Now.AddHours(3),
                claims:authclaims,
                signingCredentials:new SigningCredentials(authsignkey,SecurityAlgorithms.HmacSha256)

                );
            return token;
        }
    }
}
