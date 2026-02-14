public interface ICategoryService
{
    Task<Response<List<Category>>> GetAllAsync();
    Task<Response<CategoryDto>> GetByIdAsync(int id);
    Task<Response<string>> AddAsync(CategoryDto categoryDto);
     Task<Response<string>> UpdateAsync(int id, CategoryDto categoryDto);
    Task<Response<string>> DeleteAsync(int id);
}