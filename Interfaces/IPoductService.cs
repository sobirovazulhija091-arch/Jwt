public interface IProductService
{
    Task<Response<List<ProductDto>>> GetAllAsync();
    Task<Response<ProductDto>> GetByIdAsync(int id);
    Task<Response<string>> AddAsync(ProductDto productDto);
     Task<Response<string>> UpdateAsync(int id, ProductDto productDto);
    Task<Response<string>> DeleteAsync(int id);
}