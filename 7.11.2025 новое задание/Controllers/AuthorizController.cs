using _7._11._2025_новое_задание.Command;
using _7._11._2025_новое_задание.DTO;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Interfaces;
using MyMediator.Types;

namespace _7._11._2025_новое_задание.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class AuthorizController : Controller
    {
       
            IMediator mediator;
        public AuthorizController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(UserDTO user)
        {
            await mediator.SendAsync(new AuthorizUserCommand() { User = user });
            return Ok();
        }
    }
    
}
