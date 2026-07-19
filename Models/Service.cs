using System.ComponentModel.DataAnnotations;

namespace AgriCoop.Models
{
    public class Service
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الخدمة مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        public string Description { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "مدة الجلسة مطلوبة")]
        [StringLength(50)]
        public string Duration { get; set; }

        [Required(ErrorMessage = "نوع الخدمة مطلوب")]
        [StringLength(100)]
        public string ServiceType { get; set; }

        [Required(ErrorMessage = "الفئة المستهدفة مطلوبة")]
        [StringLength(100)]
        public string TargetGroup { get; set; }

        [Required(ErrorMessage = "حالة الخدمة مطلوبة")]
        [StringLength(50)]
        public string Status { get; set; }

        public string? ImagePath { get; set; }
    }
}