using System.Formats.Asn1;
using System.Net;
using Microsoft.EntityFrameworkCore;
public class CategoryService(ApplicationDbContext dbContext):ICategoryService
{
    private readonly ApplicationDbContext context=dbContext;

    public async Task<Response<string>> AddAsync(CategoryDto categoryDto)
    {
       var category=new Category
       {
        Name=categoryDto.Name,
       };
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"Category added successfully");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var del = context.Categories.FindAsync(id);
        context.Remove(del);
          await context.SaveChangesAsync();
        return new  Response<string>(HttpStatusCode.OK,"Deleted successfully");
    }

    public async Task<Response<List<Category>>> GetAllAsync()
    { 
      var categories = await context.Categories.ToListAsync();
        return new Response<List<Category>>(HttpStatusCode.OK,"ok");
    }
    public async Task<Response<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await context.Categories.FindAsync(id);
       return new Response<CategoryDto>(HttpStatusCode.OK,"ok"); 
    }

    public async Task<Response<string>> UpdateAsync(int id, CategoryDto categoryDto)
    {
        var category = await context.Categories.FindAsync(id);
        category.Name=categoryDto.Name;
        context.SaveChanges();
        return new  Response<string>(HttpStatusCode.OK,"Updated successfully");
    }
}