using System.ComponentModel.DataAnnotations;

namespace StoryBlog.Models
{
    public class Story
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public string AuthorId { get; set; }
        public ApplicationUser Author { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Comment> Comments { get; set; }
    }


}
