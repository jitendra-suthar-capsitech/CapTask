using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CapTask.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("API/[controller]")]
    public class UserController : ControllerBase
    { 
        
    }
}
