using AutoMapper;
using BLL.Abstract;
using BLL.Extension;
using BLL.Validation;
using Core.Business;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using DAL.Concrete;
using Entities.DataTransferObject.CategoryDTO;
using Entities.TableModels;

namespace BLL.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IMapper _mapper;
        public CategoryManager(ICategoryDal categoryDal, IMapper mapper)
        {
            _categoryDal = categoryDal;
            _mapper = mapper;
        }
        public IResult Add(CategoryAddDTO categoryAddDTO)
        {
            var categoryMapper = _mapper.Map<Category>(categoryAddDTO);
            var validateValidator = new CategoryValidation();
            var validationResult = validateValidator.Validate(categoryMapper);

            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());


            var checkData = BusinessRules.Check(DuplicateCategoryName(categoryMapper));

            if (!checkData.IsSuccess)
                return checkData;


            _categoryDal.Add(categoryMapper);
            return new SuccesResult("Added Succesfully");
        }

        public IResult Delete(int id) //5
        {
            var categoryGet = _categoryDal.Get(x => x.Id == id);

            if (categoryGet is not null)
            {
                categoryGet.Deleted = id; //5
                                          //deleted=5
                _categoryDal.Update(categoryGet);
                return new SuccesResult("Deleted Succesfully");
            }

            return new ErrorResult("Category Not found");


        }

        public IDataResult<CategoryListDTO> Get(int id)
        {
            var categories = _categoryDal.Get(x => x.Deleted == 0 && x.Id == id);
            return new SuccessDataResult<CategoryListDTO>(_mapper.Map<CategoryListDTO>(categories));
        }

        public IDataResult<List<CategoryListDTO>> GetAll()
        {
            var categories = _categoryDal.GetAll(x => x.Deleted == 0);
            return new SuccessDataResult<List<CategoryListDTO>>(_mapper.Map<List<CategoryListDTO>>(categories));
        }

        public IResult Update(CategoryUpdateDTO categoryUpdateDTO)
        {
            var categoryMapper = _mapper.Map<Category>(categoryUpdateDTO);

            var validateValidator = new CategoryValidation();
            var validationResult = validateValidator.Validate(categoryMapper);

            if (!validationResult.IsValid)
                return new ErrorResult(validationResult.Errors.FluentErrorString());


            var checkData = BusinessRules.Check(DuplicateCategoryName(categoryMapper));

            if (!checkData.IsSuccess)
                return checkData;

            _categoryDal.Update(categoryMapper);
            return new SuccesResult("Updated Succesfully");
        }



        public IResult DuplicateCategoryName(Category category)
        {
            var categoryName = _categoryDal.Get(x => x.Name == category.Name && x.Deleted == 0);

            if (categoryName is not null)
            {
                return new ErrorResult("Duplicate Name");
            }

            return new SuccesResult();
        }
    }
}
