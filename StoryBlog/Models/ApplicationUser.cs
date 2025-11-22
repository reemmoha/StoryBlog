using Microsoft.AspNetCore.Identity;

namespace StoryBlog.Models
{

    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public ICollection<Story> Stories { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }


}
