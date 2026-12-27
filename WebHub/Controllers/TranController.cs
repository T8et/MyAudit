using Common.HttpServices;
using Common.Response;
using Common.Services;
using Common.WebResponse;
using DataHub.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static Common.HttpServices.SrvcHttp;

namespace WebHub.Controllers
{
    public class TranController : Controller
    {
        private readonly ISrvcHttp _http;
        private readonly SrvcToken _srvc;

        public TranController(ISrvcHttp http, SrvcToken srvc)
        {
            _http = http;
            _srvc = srvc;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ActionName("AddNew")]
        public async Task<IActionResult> AddNew(BtTran data)
        {
            var authData = HttpContext.Session.GetString("Authorization");
            if (!string.IsNullOrEmpty(authData))
            {
                var parts = authData.Split(':');
                var token = parts[0];
                var reqAcc = parts.Length > 1 ? parts[1] : "";
                if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(reqAcc))
                {
                    TempData["isSuccess"] = false;
                    TempData["message"] = "Invalid session data";
                    return RedirectToRoute("Home");
                }

                var user = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );

                var result = await _http.SendAsync<RspCommon<BtTran>>(
                    $"Tran/CreateTran",
                    ReqType.POST,
                    data
                );

                var grpdata = await _http.SendAsync<RspCommon<BtGrp>>(
                    $"Group/UserGrp/{user.Data!.UserId}",
                    ReqType.GET
                );

                if (result is not null && user is not null && grpdata is not null)
                {
                    var respData = new RespAddNewModel()
                    {
                        UserData = user,
                        TranData = result,
                        UserGrp = grpdata
                    };
                    return RedirectToAction("AddNew", "Home", respData);
                }
                var resData = new RespAddNewModel()
                {
                    UserData = user,
                    UserGrp = grpdata
                };
                return RedirectToAction("AddNew", "Home", resData);
            }
            else
            {
                TempData["isSuccess"] = false;
                TempData["message"] = "Session expired. Please log in again.";
                return RedirectToRoute("Home");
            }
        }
    }
}
