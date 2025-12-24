using Entities.TableModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Validation
{
    public class CategoryValidation : AbstractValidator<Category>
    {
        public CategoryValidation()
        {
            RuleFor(x => x.Name)
                              .Length(3, 250)
                              .WithMessage("min 3 and max 250")
                              .NotEmpty()
                              .WithMessage("Name not empty");
        }
    }
}
