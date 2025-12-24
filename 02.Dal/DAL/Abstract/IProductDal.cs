using Core.Abstract;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abstract
{
    public interface IProductDal : IBaseRepository<Product>
    {
        List<Product> ProductGetAll();
        Product GetByProductId(int id);
    }
}

