using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters")]
        [DisplayName("Category Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1500 characters")]
        [DisplayName("Description Name")]
        public string Description { get; set; }

        // علاقة One-to-Many كل كاتيجوري ليه منتجات كتير
        public ICollection<Product> Products { get; set; }
    }
}
