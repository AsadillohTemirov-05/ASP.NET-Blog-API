using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.DTOs;
using BlogApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController:ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService=blogService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var blogs=await  _blogService.GetAllBlogsAsync();
            return Ok(blogs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var blog=await _blogService.GetBlogByIdAsync(id);

            return Ok(blog);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBlogDto dto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            var createdBlog=await _blogService.CreateBlogAsync(dto);;
            return CreatedAtAction(nameof(GetById),new {id=createdBlog.Id},createdBlog);

        }


           [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBlogDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _blogService.UpdateBlogAsync(id, dto);
            if (!updated)
                return NotFound(new { Message = "Blog not found" });

            return NoContent();
        }

        // DELETE: api/blog/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _blogService.DeleteBlogAsync(id);
            if (!deleted)
                return NotFound(new { Message = "Blog not found" });

            return NoContent();
        }


    }
}