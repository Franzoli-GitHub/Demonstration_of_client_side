using Microsoft.AspNetCore.Mvc;

namespace clientsideexample.Controllers
{
    public class ClientSideController : Controller
    {
        public IActionResult WindowSize()
        {
            return View();
        }

        public IActionResult JQueryWindow()
        {
            return View();
        }

        public IActionResult AjaxDemo()
        {
            return View();
        }

        public IActionResult AjaxData()
        {
            var data = new { message = "Response from server", timestamp = DateTime.Now.ToString("HH:mm:ss") };
            return Json(data);
        }
    }
}
