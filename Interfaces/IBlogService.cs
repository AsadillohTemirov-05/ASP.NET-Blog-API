using BlogApi.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogApi.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogDto>> GetAllBlogsAsync();
        Task<BlogDto?> GetBlogByIdAsync(int id);
        Task<BlogDto> CreateBlogAsync(CreateBlogDto dto);
        Task<bool> UpdateBlogAsync(int id, UpdateBlogDto dto);
        Task<bool> DeleteBlogAsync(int id);
    }
}
