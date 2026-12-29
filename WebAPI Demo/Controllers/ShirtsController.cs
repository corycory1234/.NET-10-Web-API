using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Demo.Filters;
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
        [Shirt_ValidationShirtFilter]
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
        [Shirt_ValidationShirtFilter]
        [Shirt_ValidateUpdateShirtFilter]
        public IActionResult UpdateShirt(int Id, Shirt shirt)
        {
            try
            {
                ShirtRepository.UpdateShirt(shirt);
            }
            catch
            {
                // 4.1 如果更新襯衫前, 該襯衫已經從DB刪除, 就丟 404-NotFound
                if (!ShirtRepository.ShirtExists(Id)) {
                    return NotFound();
                }
                // 4.2 如果不是上述原因, 就丟 throw, 是 500錯誤
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{Id}")]
        public IActionResult DeleteShirt(int Id)
        {
            return Ok($"DELETE-刪除襯衫{Id}");
        }
    }
}
