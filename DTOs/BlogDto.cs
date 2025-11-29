using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApi.DTOs
{
    public class BlogDto
    {

           public int Id { get; set; }                  // Post ID
        public string Title { get; set; } = string.Empty;   // Post sarlavhasi
        public string Content { get; set; } = string.Empty; // Post mazmuni
        public DateTime CreatedAt { get; set; }       // Yaratilgan sana
        
    }
}