using BLL.Abstract;
using Entities.DataTransferObject.CategoryDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var Alldata = _categoryService.GetAll().Data;
            return Ok(Alldata);
        }

        [HttpGet("{id}")]
        public IActionResult GetbyId(int id)
        {
            var Alldata = _categoryService.Get(id).Data;
            return Ok(Alldata);
        }

        [HttpPost]
        public IActionResult Add(CategoryAddDTO categoryAddDTO)
        {
            _categoryService.Add(categoryAddDTO);
            return Ok("201");
        }

        [HttpPut]
        public IActionResult Update(CategoryUpdateDTO  categoryUpdateDTO)
        {
            _categoryService.Update(categoryUpdateDTO);
            return Ok("200");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            _categoryService.Delete(id);
            return Ok("Deleted Succesfuly");
        }
    }
}
