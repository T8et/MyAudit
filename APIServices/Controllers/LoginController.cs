using Common.Services;
using Common.WebResponse;
using DataHub.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using Newtonsoft.Json;

namespace APIServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AppDBContext _db;

        private readonly SrvcToken _srvc;

        public LoginController(AppDBContext db, SrvcToken srvc)
        {
            _db = db;
            _srvc = srvc;
        }

        [HttpPost("Signin")]
        public async Task<IActionResult> login(ReqLoginModel data)
        {
            var user = await _db.BtUsers.FirstOrDefaultAsync(u => u.UserId == data.usercode && u.UserPass == data.password && u.UserSts == "1");
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            var repvalue = new RespLoginModel
            {
                expireTime = DateTime.Now.AddMinutes(15),
                token = Guid.NewGuid().ToString(),
                reqAcc = user.UserId
            };

            var jsonString = JsonConvert.SerializeObject(repvalue);
            var token = _srvc.encryptData(jsonString);

            var model = new RespAccessToken
            {
                accessToken = token,
            };

            return Ok(model);
        }
    }
}
