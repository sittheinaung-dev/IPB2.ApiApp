using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPB2.ApiApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAccount()
        {
            return Ok("GetAccount");
        }

        [HttpPost]
        public IActionResult CreateAccount()
        {
            return Ok("CreateAccount");
        }

        [HttpPut]
        public IActionResult UpsertAccount()
        {
            return Ok("UpsertAccount");
        }

        [HttpPatch]
        public IActionResult UpdateAccount()
        {
            return Ok("UpdateAccount");
        }

        [HttpDelete]
        public IActionResult DeleteAccount()
        {
            return Ok("DeleteAccount");
        }
    }
}
