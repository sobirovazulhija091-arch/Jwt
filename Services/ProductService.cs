using System.Net;

public class ProductService(ApplicationDbContext dbContext):IProductService
{
    private readonly ApplicationDbContext context=dbContext;

    public async Task<Response<string>> AddAsync(ProductDto productDto)
    {
        var Product=new Product
        {
            Name=productDto.Name,
            Price=productDto.Price,
            CategoryId=productDto.CategoryId
        }
        ;
        await context.Products.AddAsync(Product);
        await context.SaveChangesAsync();
        return new  Response<string>(HttpStatusCode.OK,"Product added successfully");
    }

    public async  Task<Response<string>> DeleteAsync(int id)
    {
       var del = context.Products.FindAsync(id);
        context.Remove(del);
          await context.SaveChangesAsync();
        return new  Response<string>(HttpStatusCode.OK,"Deleted successfully");
    }

    public async Task<Response<List<ProductDto>>> GetAllAsync()
    {
        var products =   context.Products.ToList();
        return new Response<List<ProductDto>>(HttpStatusCode.OK,"ok");
    }

    public async Task<Response<ProductDto>> GetByIdAsync(int id)
    {
       var product = await context.Products.FindAsync(id);
        return new Response<ProductDto>(HttpStatusCode.OK,"Founded");
    }

    public async Task<Response<string>> UpdateAsync(int id, ProductDto productDto)
    {
        var product = await context.Products.FindAsync(id);
        product.Name=productDto.Name;
        product.Price=productDto.Price;
        product.CategoryId=productDto.CategoryId;
        context.SaveChanges();
        return new  Response<string>(HttpStatusCode.OK,"Updated successfully");
    }
}