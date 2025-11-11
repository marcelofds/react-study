using Microsoft.AspNetCore.Mvc;
using ProductManagement.Services.Interfaces;

namespace ProductManagement.Controllers;
[ApiController]
[Route("api/[Controller]/products")]
public class ProductsController : ControllerBase
{
    private IProductService _service;
    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        return Ok(await _service.GetAllProducts());
    }
}