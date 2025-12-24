using BLL.Abstract;
using BLL.Concrete;
using Entities.TableModels;
using Microsoft.AspNetCore.Mvc;

namespace CommerceMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public ProductController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var AllProduct = _productService.GetAll().Data;
            return View(AllProduct);
        }

        public IActionResult Details()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["Categories"] = _categoryService.GetAll().Data;
            return View();
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            _productService.Add(product);
            return RedirectToAction("Index");
        }




    }
}
