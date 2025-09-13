using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(80, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 80 characters")]
        [DisplayName("Product Name")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1500 characters")]
        [DisplayName("Description Name")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, 2000, ErrorMessage = "Quantity must be between 0 and 2000")]
        public int Quantity { get; set; }

        [Display(Name = "Image Path")]
        public string ImagePath { get; set; }

        [NotMapped]
        public IFormFile Image { get; set; }

        // العلاقة مع الكاتيجوري (كل منتج مرتبط بواحد كاتيجوري)
        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
