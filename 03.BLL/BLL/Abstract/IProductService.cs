using Core.Result.Abstract;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface IProductService
    {
        IResult Add(Product product);
        IResult Update(Product product);
        IResult Delete(int id);
        IDataResult<List<Product>> GetAll();
        IDataResult<Product> Get(int id);
    }
}
