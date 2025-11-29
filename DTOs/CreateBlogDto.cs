using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApi.DTOs
{
    public class CreateBlogDto
    {
        
            [Required(ErrorMessage = "Title is required")]
        [MaxLength(100, ErrorMessage = "Title can be max 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; } = string.Empty;
    }
}