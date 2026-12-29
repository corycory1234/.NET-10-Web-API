using System.ComponentModel.DataAnnotations;

namespace WebAPI_Demo.Models.Validations
{
    public class Shirt_EnsureCorrectSizingAttribute : ValidationAttribute
    {
        // 1. override 蓋過去, 並選擇 isValid 第2種(會自動跳出2個選項, 選第2個)
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var shirt = validationContext.ObjectInstance as Shirt;

            // 2. 如果 shirt 不為 null, 也不是空字串
            if (shirt != null && !string.IsNullOrWhiteSpace(shirt.Gender))
            {
                // 3. 開始走錯誤判斷
                if (shirt.Gender.Equals("男", StringComparison.OrdinalIgnoreCase) && shirt.Size < 8)
                {
                    return new ValidationResult("男士襯衫, SIZE必須大於等於8");
                }
                else if (shirt.Gender.Equals("女", StringComparison.OrdinalIgnoreCase) && shirt.Size < 6)
                {
                    return new ValidationResult("女士襯衫, SIZE必須大於等於6");
                }
            }

            return ValidationResult.Success;
        }
    }
}