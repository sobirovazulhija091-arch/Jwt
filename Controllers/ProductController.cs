
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class ProductController(IProductService service):ControllerBase
{
    private readonly IProductService product=service;
     [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public  async Task<Response<List<ProductDto>>> GetAllAsync()
    {
        return await product.GetAllAsync();
    }
     [Authorize(Roles = "Admin,Manager")]
    [HttpGet("id")]
  public  async  Task<Response<ProductDto>> GetByIdAsync(int id)
    {
         return await product.GetByIdAsync(id);
    }
     [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
  public  async Task<Response<string>> AddAsync(ProductDto productDto)
    {
          return await product.AddAsync(productDto);
    }
     [Authorize(Roles = "Admin")]
       [Authorize(Policy = "SendEmailPolicy")]
    [HttpPut]
   public  async  Task<Response<string>> UpdateAsync(int id, ProductDto productDto)
    {
          return await product.UpdateAsync(id,productDto);
    }
     [Authorize(Roles = "Admin")]
   [HttpDelete]
   public  async Task<Response<string>> DeleteAsync(int id)
    {
          return await product.DeleteAsync(id);
    }
}