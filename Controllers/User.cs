using ecommerce.Dto;
using ecommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class User : ControllerBase
    {
        public User(EcommContext ecommContext,UserManager<ApplicationUser> userManager)
        {
            EcommContext = ecommContext;
            UserManager = userManager;
        }

        public EcommContext EcommContext { get; }
        public UserManager<ApplicationUser> UserManager { get; }
        [HttpGet]
        public async Task<IActionResult> getUsers()
        {

            var users = UserManager.Users.Select(u => new UserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                email = u.Email

            }).ToList();
            
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            return Ok( await UserManager.FindByIdAsync($"{id}"));

        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser();
                user.UserName = registerDto.userName;
                user.Email = registerDto.email;


                IdentityResult identityResult = await UserManager.CreateAsync(user, registerDto.password);
                if (identityResult.Succeeded == true)
                {
                    
                    return Created($"/User/{user.Id}",user);
                }
                else
                {
                    return Problem("internal server error");
                }
            }

            return BadRequest();

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser([FromRoute]int id, [FromBody] updateDto updateDto)
        {
            ApplicationUser applicationUser=await UserManager.FindByIdAsync($"{id}");
            if (applicationUser != null)
            {
                applicationUser.UserName = updateDto.Username;
                applicationUser.Email = updateDto.email;

        IdentityResult identityResult=await UserManager.UpdateAsync(applicationUser);
                if (identityResult.Succeeded == true)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest();
                }

            }
            else
            {
                return NotFound();
            }

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
          ApplicationUser applicationUser=await UserManager.FindByIdAsync($"{id}");
            if (applicationUser != null)
            {
              IdentityResult identityResult=await  UserManager.DeleteAsync(applicationUser);
                if (identityResult.Succeeded == true)
                {
                    return Ok();
                }
                else
                {
                    return Problem("internal server erorr");
                }

            }
            else
            {
                return NotFound();
            }

        }
        [HttpPost("/login")]
        public async Task<IActionResult> Login(Logindto logindto)
        {
            if (ModelState.IsValid)
            {
               ApplicationUser applicationUser=await UserManager.FindByNameAsync(logindto.UserName);
                if (applicationUser != null)
                {
                 bool userPasswordValidation=await UserManager.CheckPasswordAsync(applicationUser,logindto.password);

                    if (userPasswordValidation == true)
                    {
                        //create token
                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, applicationUser.Id));
                        claims.Add(new Claim(ClaimTypes.Name, applicationUser.UserName));
                        var roles =await UserManager.GetRolesAsync(applicationUser);
                        foreach (var item in roles)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, item));

                        }
                        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("nmndsf#@#lrewkfsjkkvjvx112rerkrrhrhir3r3"));

                        SigningCredentials sign = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

                        JwtSecurityToken token = new JwtSecurityToken(

                           issuer: "https://localhost:7168/",
                           audience: "https://localhost:4200/",
                           expires: DateTime.Now.AddHours(2),
                           claims: claims,
                           signingCredentials: sign
                            );
                        return Ok(new
                        {
                            mytoken = new JwtSecurityTokenHandler().WriteToken(token),
                            expires = DateTime.Now.AddHours(2)
                        });

                    }
                    else
                    {
                        return Unauthorized("Wrong userName or password");
                    }

                }
                else
                {
                    return NotFound("Wrong userName or password");
                }
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
