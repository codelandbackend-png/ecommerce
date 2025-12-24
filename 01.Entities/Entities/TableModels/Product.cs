using Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.TableModels
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        [NotMapped]
        public string CategoryName {  get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }

}
