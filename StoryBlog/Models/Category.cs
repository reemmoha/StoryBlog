namespace StoryBlog.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Story> Stories { get; set; }
    }

}
