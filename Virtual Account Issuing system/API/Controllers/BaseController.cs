using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Issuing_system.Application.Models.ReponseModels;


namespace Virtual_Account_Issuing_system.API.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        protected BaseController()
        {
        }

        protected IActionResult Success<T>(T data, string message = "Success")
        {
            return Ok(new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            });
        }

        protected new IActionResult Response<T>(ApiResponse<T> response)
        {
           
            return response.StatusCode switch
            {
                StatusCodes.Status200OK => Ok(response),
                StatusCodes.Status201Created => Created(string.Empty, response),
                StatusCodes.Status204NoContent => NoContent(),

                StatusCodes.Status400BadRequest => BadRequest(response),
                StatusCodes.Status401Unauthorized => Unauthorized(response),
                StatusCodes.Status403Forbidden => StatusCode(StatusCodes.Status403Forbidden, response),
                StatusCodes.Status404NotFound => NotFound(response),
                StatusCodes.Status409Conflict => Conflict(response),

                StatusCodes.Status500InternalServerError =>
                    StatusCode(StatusCodes.Status500InternalServerError, response),

                _ => StatusCode(response.StatusCode, response)
            };
        
        }
            
        
        protected IActionResult Fail(string message)
        {
            return BadRequest(new ApiResponse<object>
            {
                IsSuccess = false,
                Message = message,
                Data = null
            });
        }
    }
}
