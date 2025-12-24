using Core.Entities;

namespace Entities.TableModels
{
    public class Category : BaseEntity
    {
        public Category()
        {
            Products = new List<Product>();
        }
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
