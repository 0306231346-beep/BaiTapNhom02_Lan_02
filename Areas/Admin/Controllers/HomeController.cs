using Microsoft.AspNetCore.Mvc;

namespace BaiTapNhom02_Lan_02.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult QTri()
        {
            ViewData["Title"] = "Trang Quan Tri";
            ViewBag.Message= "Trang Quan Tri";
            return View();
        }
        public IActionResult Qlsp()
        {
            ViewData["Title"] = "Trang Quan Ly San Pham";
            ViewBag.Message = "Trang Quan Ly San Pham";
            return View();
        }
    }
}
