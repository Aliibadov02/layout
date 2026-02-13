using Microsoft.AspNetCore.Mvc;
using layout.Data;
using layout.Models;

namespace layout.Controllers;

public class ProductsController : Controller
{
    // GET: /Products  (GetAll)
    public IActionResult Index()
    {
        var list = ProductRepository.GetAll();
        ViewBag.Count = list.Count;                 // ViewBag nümunəsi
        ViewData["TitleText"] = "All Products";     // ViewData nümunəsi
        return View(list);
    }

    // GET: /Products/Details/5 (GetProductById)
    public IActionResult Details(int id)
    {
        var product = ProductRepository.GetById(id);

        if (product is null)
        {
            TempData["Msg"] = $"Product tapılmadı. Id={id}";
            return RedirectToAction("Index");
        }

        return View(product);
    }


    // GET: /Products/Create (Add - form)
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Product());
    }

    // POST: /Products/Create (Add)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        ProductRepository.Add(product);
        TempData["Msg"] = $"'{product.Name}' əlavə olundu ✅";   // TempData
        return RedirectToAction(nameof(Index));
    }

    // POST: /Products/Delete/5 (Remove)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var ok = ProductRepository.Remove(id);
        TempData["Msg"] = ok ? "Silindi ✅" : "Silinmədi ❌";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Products/ByPrice?min=10&max=100 (GetProductsByPrice)
    [HttpGet]
    public IActionResult ByPrice(decimal? min, decimal? max)
    {
        min ??= 0;
        max ??= decimal.MaxValue;

        var filtered = ProductRepository.GetByPrice(min.Value, max.Value);

        ViewBag.Min = min;
        ViewBag.Max = max;
        return View(filtered);
    }
}
