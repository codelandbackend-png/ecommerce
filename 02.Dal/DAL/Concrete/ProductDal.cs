using Core.Concrete;
using DAL.Abstract;
using DAL.Database;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Concrete
{
    public class ProductDal : BaseRepository<Product, ApplicationDbContext>, IProductDal
    {
        private readonly ApplicationDbContext _context;
        public ProductDal(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public Product GetByProductId(int id)
        {
            return null;
        }

        public List<Product> ProductGetAll()
        {
            var result = from product in _context.Products
                         join category in _context.Categories
                         on product.CategoryId equals category.Id
                         where product.Deleted == 0
                         select new Product
                         {
                             Id = product.Id,
                             Name = product.Name,
                             Description = product.Description,
                             Price = product.Price,
                             Stock = product.Stock,
                             CategoryName = category.Name,
                         };

            return result.ToList();
        }
    }
}
