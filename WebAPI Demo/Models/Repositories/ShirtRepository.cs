namespace WebAPI_Demo.Models.Repositories
{
    public static class ShirtRepository
    {
        // 1. Models資料夾 >> Repositories資料夾 >> ShirtRepository.cs 這支就是內存資料庫
        private static List<Shirt> shirts = new List<Shirt>()
        {
            new Shirt { ShirtId = 1, Brand = "NIKE", Color = "藍", Gender= "男", Price = 799, Size = 7 },
            new Shirt { ShirtId = 2, Brand = "ADIDAS", Color = "黑", Gender= "女", Price = 599, Size = 7 },
            new Shirt { ShirtId = 3, Brand = "UNDERARMOR", Color = "綠", Gender= "男", Price = 1199, Size = 8 },
            new Shirt { ShirtId = 4, Brand = "PUMA", Color = "白", Gender= "女", Price = 499, Size = 6 }
        };

        // 3. GET - 取得襯衫列表
        public static List<Shirt> GetShirt()
        {
            return shirts;
        }

        // 建議搭配2個函式
        // 1. LINQ - 有任何一個(意指Any), 就返回 true
        public static bool ShirtExists(int Id)
        {
            return shirts.Any((item) => item.ShirtId == Id);
        }

        // 2. LINQ - 拉出指定 T恤
        public static Shirt? GetShirtById(int Id)
        {
            return shirts.FirstOrDefault((item) => item.ShirtId == Id);
        }

        // 5. 驗證同襯衫, 不可四種同樣屬性 於 AddShirt 中, 全都一模一樣
        public static Shirt? GetShirtByProperties(string? brand, string? gender, string? color, int? size)
        {
            return shirts.FirstOrDefault((item) =>
                // 5.1 這些語法可自己再了解, 大概就是參數不可為空值或空白, 並且要再跟原有的 襯衫陣列做比對
                !string.IsNullOrWhiteSpace(brand) &&
                !string.IsNullOrWhiteSpace(item.Brand) &&
                item.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(gender) &&
                !string.IsNullOrWhiteSpace(item.Gender) &&
                item.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(color) &&
                !string.IsNullOrWhiteSpace(item.Color) &&
                item.Color.Equals(color, StringComparison.OrdinalIgnoreCase) &&
                size.HasValue && 
                item.Size.HasValue && 
                size.Value == item.Size.Value
            );
        }

        // 4. POST - 新增襯衫
        public static void AddShirt(Shirt shirt)
        {   
            // 4.1 LINQ - Max 取得最大 (當下陣列拿到最大 ShirtId)
            int maxId = shirts.Max((item) => item.ShirtId);
            shirt.ShirtId = maxId + 1;
            shirts.Add(shirt);
        }

        // 6. PUT - 更新襯衫
        public static void UpdateShirt(Shirt shirt)
        {
            var shirtToUpdate = shirts.First((item) => item.ShirtId == shirt.ShirtId);
            // 6.1 由於是學習階段, 因此先沒碰 AutoMapper
            shirtToUpdate.Brand = shirt.Brand;
            shirtToUpdate.Price = shirt.Price;
            shirtToUpdate.Color = shirt.Color;
            shirtToUpdate.Size = shirt.Size;
            shirtToUpdate.Gender = shirt.Gender;
        }

        // 7. DELETE - 刪除襯衫
        public static void DeleteShirt(int shirtId)
        {
            var shirt = GetShirtById(shirtId);
            if(shirt != null)
            {
                shirts.Remove(shirt);
            }
        }
    }
}
