using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriCoop.Models
{
    public class Farm
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المزرعة مطلوب")]
        [StringLength(100)]
        public string FarmName { get; set; }

        [Required(ErrorMessage = "المنطقة مطلوبة")]
        [StringLength(100)]
        public string Region { get; set; }

        [Required(ErrorMessage = "المدينة / المحافظة مطلوبة")]
        [StringLength(100)]
        public string Location { get; set; }

        [Required(ErrorMessage = "نوع المحصول مطلوب")]
        [StringLength(100)]
        public string CropType { get; set; }

        [Required(ErrorMessage = "مساحة المزرعة مطلوبة")]
        public double Area { get; set; }

        [StringLength(100)]
        public string? IrrigationMethod { get; set; }

        public string? MainCrops { get; set; }

        [Url(ErrorMessage = "رابط غير صالح")]
        public string? GoogleMapsLink { get; set; }

        public string? Description { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }
    }
}