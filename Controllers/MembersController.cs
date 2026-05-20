using DatingApp.Data;
using DatingApp.Entites;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase
    {

        [HttpGet]

        public async Task<ActionResult<List<AppUser>>> GetMembers()
        {
            var response = await context.Users.ToListAsync();
            return Ok(response) ;
        }

        [HttpGet("{id}")]

        public async  Task<ActionResult<AppUser>> GetMember(string id)
        {
            var response= await context.Users.FindAsync(id);

            if(response== null)
            {
                return BadRequest();
            }
            return response;
        }
    }
}
