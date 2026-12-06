using Microsoft.AspNetCore.Mvc;
using MVC_S1.Models;

namespace MVC_S1.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> Products =
    [
        new Product { Id = 1, Name = "Training Shoes", Category = "Fitness", Price = 1200 },
        new Product { Id = 2, Name = "Gym Bag", Category = "Accessories", Price = 650 },
        new Product { Id = 3, Name = "Water Bottle", Category = "Accessories", Price = 180 }
    ];

    // GET /Products?sort=price
    [HttpGet]
    public IActionResult Index([FromQuery] string? sort)
    {
        IEnumerable<Product> products = Products;
        if (string.Equals(sort, "price", StringComparison.OrdinalIgnoreCase))
        {
            products = products.OrderBy(product => product.Price);
        }

        return View(products.ToList());
    }

    // GET /Products/Details/2 — id comes from the route.
    [HttpGet]
    public IActionResult Details([FromRoute] int id)
    {
        Product? product = Products.FirstOrDefault(product => product.Id == id);
        return product is null ? NotFound() : View(product);
    }

    // GET /Products/Search?q=bag — query-string model binding.
    [HttpGet]
    public IActionResult Search([FromQuery] string? q)
    {
        IEnumerable<Product> results = string.IsNullOrWhiteSpace(q)
            ? Products
            : Products.Where(product => product.Name.Contains(q, StringComparison.OrdinalIgnoreCase));

        return View("Index", results.ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new Product());

    // Form fields are bound to the Product parameter by matching property names.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        product.Id = Products.Count == 0 ? 1 : Products.Max(item => item.Id) + 1;
        Products.Add(product);
        TempData["SuccessMessage"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("products/json/{id:int}")]
    public IActionResult JsonProduct([FromRoute] int id)
    {
        Product? product = Products.FirstOrDefault(item => item.Id == id);
        return product is null ? NotFound() : Json(product);
    }

    [HttpGet("products/status/{code:int}")]
    public IActionResult Status([FromRoute] int code) => StatusCode(code);

    [NonAction]
    public void Helper()
    {
    }
}
