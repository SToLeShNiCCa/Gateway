using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Controller]
    [Route("/api/[controller]")]
    public class GatewayController : ControllerBase
    {
        [Authorize(Roles ="Patient")]
        public async Task <ActionResult> GetAction()
        {
            return Ok("Gateway is working!");
        }
    }
}
