using System.ComponentModel.DataAnnotations;
using WebAPI_Demo.Models.Validations;

namespace WebAPI_Demo.Models
{
    public class Shirt
    {
        internal int shirtId;

        [Required]
        public int ShirtId { get; set; }

        [Required]
        public string? Brand { get; set; }

        [Required]
        public string? Color { get; set; }

        // 1. 自定義屬性 以及 自定義模型驗證之邏輯, 所以把[Required]拿掉
        [Shirt_EnsureCorrectSizing]
        public int? Size { get; set; }

        public string? Gender { get; set; }

        [Required]
        public double Price { get; set; }
    }
}
