using BLL.Abstract;
using BLL.Concrete;
using Entities.DataTransferObject.CategoryDTO;
using Entities.TableModels;
using Microsoft.AspNetCore.Mvc;

namespace CommerceMVC.Controllers
{
    //GET 
    //POST
    //PUT
    //DELETE
    //PATCH
    //localhost8080/
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var CategoryList = _categoryService.GetAll().Data;
            return View(CategoryList);
        }


        [HttpGet("id")]
        public IActionResult Detail(int id)
        {
            var categoryGet = _categoryService.Get(id).Data;
            return View(categoryGet);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(CategoryAddDTO category)
        {
            _categoryService.Add(category);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id != 0)
            {
                var categoryId = _categoryService.Get(id).Data;
                return View(categoryId);
            }

            return RedirectToAction();
        }


        [HttpPost]
        public IActionResult Edit(CategoryUpdateDTO category)
        {
            _categoryService.Update(category);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _categoryService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
