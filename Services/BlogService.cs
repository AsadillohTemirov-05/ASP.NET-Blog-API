using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.DTOs;
using BlogApi.Interfaces;
using BlogApi.Models;

namespace BlogApi.Services
{
    public class BlogService :IBlogService
    {
        private readonly IBlogRepository _blogRepository;
        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<BlogDto> CreateBlogAsync(CreateBlogDto dto)
        {
            var blog = new Blog
            {
                Title = dto.Title,
                Content = dto.Content,
                // CreatedAt will be set by DB default if configured; otherwise set here:
                // CreatedAt = DateTime.UtcNow
            };

            var createdBlog = await _blogRepository.AddAsync(blog);

            return new BlogDto
            {
                Id = createdBlog.Id,
                Title = createdBlog.Title,
                Content = createdBlog.Content,
                CreatedAt = createdBlog.CreatedAt
            };
        }

        public async Task<bool> DeleteBlogAsync(int id)
        {
            var blog = await _blogRepository.GetByIdAsync(id);
            if (blog == null) return false;

            await _blogRepository.DeleteAsync(blog);
            return true;
        }

        public async Task<IEnumerable<BlogDto>> GetAllBlogsAsync()
        {
            var blogs = await _blogRepository.GetAllAsync();
            return blogs.Select(b => new BlogDto
            {
                Id = b.Id,
                Title = b.Title,
                Content = b.Content,
                CreatedAt = b.CreatedAt
            });
        }

        public async Task<BlogDto?> GetBlogByIdAsync(int id)
        {
            var blog = await _blogRepository.GetByIdAsync(id);
            if (blog == null) return null;

            return new BlogDto
            {
                Id = blog.Id,
                Title = blog.Title,
                Content = blog.Content,
                CreatedAt = blog.CreatedAt
            };
        }

        public async Task<bool> UpdateBlogAsync(int id, UpdateBlogDto dto)
        {
            var blog = await _blogRepository.GetByIdAsync(id);
            if (blog == null) return false;

            blog.Title = dto.Title;
            blog.Content = dto.Content;

            await _blogRepository.UpdateAsync(blog);
            return true;
        }
    }
}
