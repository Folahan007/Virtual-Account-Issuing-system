using Microsoft.AspNetCore.Mvc;

namespace Virtual_Account_Issuing_system.Application.Models.ReponseModels
{

    public static class ApiResponseExtensions
    {
        public static IActionResult ToHttpResponse<T>(
            this ApiResponse<T> response, ControllerBase controller)
        {
            return response.StatusCode switch
            {
                200 => controller.Ok(response),
                201 => controller.StatusCode(201, response),
                400 => controller.BadRequest(response),
                401 => controller.Unauthorized(response),
                404 => controller.NotFound(response),
                500 => controller.StatusCode(500, response),
                _ => controller.Ok(response)
            };
        }
    }
   
}
