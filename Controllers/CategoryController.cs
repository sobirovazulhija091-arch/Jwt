
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class CategoryController(ICategoryService category): ControllerBase
{
     [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public async Task<Response<List<Category>>> GetAllAsync()
    {
       return await  category.GetAllAsync();
    }
       [Authorize(Roles = "Admin,Manager")]
    [HttpGet("id")]
     public async Task<Response<CategoryDto>> GetByIdAsync(int id)
    {
         return await  category.GetByIdAsync(id);
    }
        [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
     public async Task<Response<string>> AddAsync(CategoryDto categoryDto)
    {
         return await  category.AddAsync(categoryDto);
    }
      [Authorize(Roles = "Admin")]
      [Authorize(Policy = "SendEmailPolicy")]
    [HttpPut]
      public async Task<Response<string>> UpdateAsync(int id, CategoryDto categoryDto)
    {
         return await category.UpdateAsync(id, categoryDto);
    }
      [Authorize(Roles = "Admin")]
    [HttpDelete]
     public async Task<Response<string>> DeleteAsync(int id)
    {
         return await  category.DeleteAsync(id);
    }
}