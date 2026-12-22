using Common.HttpServices;
using Common.Services;
using Microsoft.AspNetCore.Mvc;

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
    }
}
