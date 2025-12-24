using AutoMapper;
using Entities.DataTransferObject.CategoryDTO;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Mapper
{
    public class Map : Profile
    {
        public Map()
        {
            CreateMap<Category, CategoryListDTO>().ReverseMap();
            CreateMap<CategoryAddDTO, Category>().ReverseMap();
            CreateMap<CategoryUpdateDTO, Category>().ReverseMap();
        }
    }
}
