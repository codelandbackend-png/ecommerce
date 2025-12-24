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
    public class CategoryDal : BaseRepository<Category, ApplicationDbContext>, ICategoryDal
    {
        private readonly ApplicationDbContext context;
        public CategoryDal(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
