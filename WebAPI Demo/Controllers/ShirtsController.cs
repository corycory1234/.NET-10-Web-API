using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Demo.Filters;
using WebAPI_Demo.Filters.ActionFilters;
using WebAPI_Demo.Filters.ExceptionFilters;
using WebAPI_Demo.Models;
using WebAPI_Demo.Models.Repositories;

namespace WebAPI_Demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShirtsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetShirtList()
        {
            return Ok(ShirtRepository.GetShirt());
        }

        [HttpGet("{Id}")]
        // 1. 放入 Http 代碼驗證, 執行方函式前, 會先驗證 Id
        [Shirt_ValidateShirtFilter]
        public IActionResult GetShirtById(int Id)
        {
            // 2. Return 出去, 用 內存儲存庫 - Repositories 資料夾
            return Ok(ShirtRepository.GetShirtById(Id));
        }

        // 3. 201狀態碼 - 新增襯衫
        [HttpPost]
        [Shirt_ValidateCreateShirtFilter]
        public IActionResult CreateShirt([FromBody] Shirt shirt)
        {
            // 3.1 沒衝突, 才可加入到陣列物件
            ShirtRepository.AddShirt(shirt);

            // 3.2 CreatedAtAction - 是屬於 201狀態碼 Created, 可以丟3個參數 (這邊較容易混淆))
            return CreatedAtAction(
                nameof(GetShirtById),
                new { id = shirt.ShirtId },
                shirt
                );
        }

        // 4. UPDATE - 更新襯衫 - 204 無內容
        [HttpPut("{Id}")]
        [Shirt_ValidateShirtFilter]
        [Shirt_ValidateUpdateShirtFilter]
        [Shirt_HandleUpdateExceptionsFilter]
        public IActionResult UpdateShirt(int Id, Shirt shirt)
        {
            ShirtRepository.UpdateShirt(shirt);
            return NoContent();
        }

        [HttpDelete("{Id}")]
        [Shirt_ValidateShirtFilter]
        public IActionResult DeleteShirt(int Id)
        {
            // 5. 先透過 ID 
            var shirt = ShirtRepository.GetShirtById(Id);
            ShirtRepository.DeleteShirt(Id);

            return Ok(shirt);
        }
    }
}
