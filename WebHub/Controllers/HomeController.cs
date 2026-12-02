using Azure.Core;
using Common.HttpServices;
using Common.Services;
using Common.WebResponse;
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
                return RedirectToAction("Login");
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
                return RedirectToAction("Login");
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


        public async Task<IActionResult> HomePage()
        {
            return View();
        }
    }
}
