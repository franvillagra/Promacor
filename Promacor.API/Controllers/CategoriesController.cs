using Microsoft.AspNetCore.Mvc;
using Promacor.API.Services;

namespace Promacor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await productService.GetCategoriesAsync();
        return Ok(categories);
    }
}
