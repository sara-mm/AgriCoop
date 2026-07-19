using System.ComponentModel.DataAnnotations;

namespace AgriCoop.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        public string Description { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "التصنيف مطلوب")]
        [StringLength(100)]
        public string Category { get; set; }

        [Required(ErrorMessage = "الوزن مطلوب")]
        [StringLength(50)]
        public string Weight { get; set; }

        [Required(ErrorMessage = "الكمية المتوفرة مطلوبة")]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public string? ImagePath { get; set; }
    }
}