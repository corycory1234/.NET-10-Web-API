using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebAPI_Demo.Models;
using WebAPI_Demo.Models.Repositories;

namespace WebAPI_Demo.Filters.ActionFilters
{
    public class Shirt_ValidateCreateShirtFilterAttribute: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // 1.  ShirtController.cs - CreateShirt 函式, 參數是 shirt, 所以 ActionArguments後面放["shirt"]
            var shirt = context.ActionArguments["shirt"] as Shirt;
            if(shirt == null)
            {
                context.ModelState.AddModelError("Shirt", "Shirt 是 NULL !");
                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest 
                };
                context.Result = new BadRequestObjectResult(problemDetails);
            }
            else
            {
                var existingShirt = ShirtRepository.GetShirtByProperties(shirt.Brand, shirt.Gender, shirt.Color, shirt.Size);
                if (existingShirt != null)
                {
                    context.ModelState.AddModelError("Shirt", "該 Shirt 已存在!");
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest
                    };
                    context.Result = new BadRequestObjectResult(problemDetails);
                }
            }

        }
    }
}
