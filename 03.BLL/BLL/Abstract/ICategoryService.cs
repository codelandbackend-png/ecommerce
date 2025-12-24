using Core.Result.Abstract;
using Entities.DataTransferObject.CategoryDTO;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface ICategoryService
    {
        IResult Add(CategoryAddDTO categoryAddDTO);
        IResult Update(CategoryUpdateDTO categoryUpdateDTO);
        IResult Delete(int id);
        IDataResult<List<CategoryListDTO>> GetAll();
        IDataResult<CategoryListDTO> Get(int id);
    }
}
