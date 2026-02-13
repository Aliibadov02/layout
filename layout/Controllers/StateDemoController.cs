using Microsoft.AspNetCore.Mvc;

namespace layout.Controllers;

public class StateDemoController : Controller
{
   
    public IActionResult Index()
    {
        ViewData["VD"] = "ViewData ilə gələn mesaj";
        ViewBag.VB = "ViewBag ilə gələn mesaj";

        TempData["TempOnce"] = "TempData: redirectdən sonra da qalır (1 dəfəlik)";
        return View();
    }

    public IActionResult GoTemp()
    {
        TempData["Result"] = "Bu TempData başqa action-a daşındı ✅";
        return RedirectToAction(nameof(TempResult));
    }

    public IActionResult TempResult()
    {
        return View();
    }
}
