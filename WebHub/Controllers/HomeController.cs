using Azure.Core;
using Common.HttpServices;
using Common.Response;
using Common.Services;
using Common.WebResponse;
using DataHub.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using WebHub.Models;
using static Common.HttpServices.SrvcHttp;

namespace WebHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISrvcHttp _http;
        private readonly SrvcToken _srvc;

        public HomeController(ISrvcHttp http, SrvcToken srvc)
        {
            _http = http;
            _srvc = srvc;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ActionName("SignIn")]
        public async Task<IActionResult> Login(ReqLoginModel data)
        {
            var result = await _http.SendAsync<RespAccessToken>(
                "Login/Signin",
                ReqType.POST,
                data
            );

            if (result == null || string.IsNullOrEmpty(result.accessToken))
            {
                TempData["isSuccess"] = false;
                TempData["message"] = "Invalid User";
                return RedirectToRoute("Home");
            }

            // Decrypt token
            var decryptedJson = _srvc.decryptData(result.accessToken);
            var loginResponse = JsonConvert.DeserializeObject<RespLoginModel>(decryptedJson);

            // Check expiration
            if (loginResponse?.expireTime < DateTime.Now)
            {
                TempData["isSuccess"] = false;
                TempData["message"] = "Session Expired";
                HttpContext.Response.Cookies.Delete("Authorization");
                return RedirectToRoute("Home");
            }

            var opts = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.Now.AddMinutes(10),
                SameSite = SameSiteMode.Lax,
                Secure = false
            };

            // Save token in session/cookie
            var token = $"{loginResponse?.token}:{loginResponse?.reqAcc}";

            HttpContext.Session.SetString("Authorization", token);

            TempData["isSuccess"] = true;
            TempData["message"] = "Login Successful";
            TempData["accname"] = data.usercode;
            return RedirectToAction("HomePage");
        }


        [ActionName("HomePage")]
        public async Task<IActionResult> HomePage(int page = 1)
        {
            var authData = HttpContext.Session.GetString("Authorization");

            if (!string.IsNullOrEmpty(authData))
            {
                var parts = authData.Split(':');

                var token = parts[0];
                var reqAcc = parts.Length > 1 ? parts[1] : "";

                if(string.IsNullOrEmpty(token) || string.IsNullOrEmpty(reqAcc))
                {
                    TempData["isSuccess"] = false;
                    TempData["message"] = "Invalid session data";
                    return RedirectToRoute("Home");
                }

                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );

                var account = result.Data;

                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Paginated?page={page}&pageSize=6",
                    ReqType.GET
                );

                var list = tranlist.Data;

                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list
                };

                return View(RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("Ascending")]
        public async Task<IActionResult> Ascending(int page = 1, int size = 6)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Ascend?page={page}&pageSize={size}",
                    ReqType.GET
                );
                var list = tranlist.Data;
                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list
                };
                return View("HomePage", RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("Descending")]
        public async Task<IActionResult> Descending(int page = 1, int size = 6)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Descend?page={page}&pageSize={size}",
                    ReqType.GET
                );
                var list = tranlist.Data;
                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list
                };
                return View("HomePage", RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("Expand")]
        public async Task<IActionResult> Expand(int page = 1, int pagesize = 100)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Descend?page={page}&pageSize={pagesize}",
                    ReqType.GET
                );
                var list = tranlist.Data;
                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list,
                    fullpage = true
                };
                return View("HomePage", RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("Mini")]
        public async Task<IActionResult> Mini(int page = 1, int pagesize = 6)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Descend?page={page}&pageSize={pagesize}",
                    ReqType.GET
                );
                var list = tranlist.Data;

                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list
                };

                return View("HomePage",RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("ExpAscending")]
        public async Task<IActionResult> ExpAscending(int page = 1, int size = 100)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Ascend?page={page}&pageSize={size}",
                    ReqType.GET
                );
                var list = tranlist.Data;
                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list,
                    fullpage = true
                };
                return View("HomePage", RespHomePage);
            }
            return RedirectToRoute("Home");
        }

        [ActionName("ExpDescending")]
        public async Task<IActionResult> ExpDescending(int page = 1, int size = 100)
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );
                var account = result.Data;
                var tranlist = await _http.SendAsync<RspCommon<RespTranList>>(
                    $"Tran/Descend?page={page}&pageSize={size}",
                    ReqType.GET
                );
                var list = tranlist.Data;
                var RespHomePage = new RespHomePage
                {
                    UserData = account,
                    lstdata = list,
                    fullpage = true
                };
                return View("HomePage", RespHomePage);
            }
            return RedirectToRoute("Home");
        }


        [ActionName("AddNew")]
        public async Task<IActionResult> AddNew()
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
                var result = await _http.SendAsync<RspCommon<BtUser>>(
                    $"User/{reqAcc}",
                    ReqType.GET
                );

                var grpdata = await _http.SendAsync<RspCommon<BtGrp>>(
                    $"Group/UserGrp/{result.Data!.UserId}",
                    ReqType.GET
                );

                if(result == null || grpdata == null)
                {
                    TempData["isSuccess"] = false;
                    TempData["message"] = "Failed to retrieve user or group data";
                    return RedirectToRoute("Home");
                }
                var AddNewData = new RespAddNewModel()
                {
                    UserData = result,
                    UserGrp = grpdata
                };
                return View(AddNewData);
            }
            return RedirectToRoute("Home");
        }
    }
}
