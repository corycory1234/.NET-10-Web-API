using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebAPI_Demo.Models.Repositories;

namespace WebAPI_Demo.Filters.ActionFilters
{
    public class Shirt_ValidateShirtFilterAttribute: ActionFilterAttribute
    {
        // 1. OnActionExecuting - 用來驗證數據
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // 2. 拉出 Id 參數
            var shirtId = context.ActionArguments["Id"] as int?;
            if (shirtId.HasValue)
            {
                // 2.1 shirtId 錯誤處理
                if (shirtId.Value <= 0)
                {
                    context.ModelState.AddModelError("ShirtId", "ShirtId 無效!");
                    // 2.2 由於 return 出去的欄位格式, 400跟404長的完全不一樣, 因此使用 ValidationProblemDetails 去統一欄位
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest
                    };
                    context.Result = new BadRequestObjectResult(problemDetails);
                }
                // 2.3 若 shirtId 不存在, 不可使用 Repository 的假數據
                else if (!ShirtRepository.ShirtExists(shirtId.Value))
                {
                    context.ModelState.AddModelError("ShirtId", "該襯衫不存在!");                    // 2.2 由於 return 出去的欄位格式, 400跟404長的完全不一樣, 因此使用 ValidationProblemDetails 去統一欄位
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status404NotFound
                    };
                    context.Result = new NotFoundObjectResult(problemDetails);
                }
            }
        }
    }
}
