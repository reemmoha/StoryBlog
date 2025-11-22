using Microsoft.AspNetCore.Identity;
using StoryBlog.Models;
namespace StoryBlog.Data
{


    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            context.Database.EnsureCreated();

            // =======================
            // Categories
            // =======================
            var categories = new List<string> { "Fantasy", "Romance", "Adventure", "Horror" };

            foreach (var catName in categories)
            {
                if (!context.Categories.Any(c => c.Name == catName))
                {
                    context.Categories.Add(new Category { Name = catName });
                }
            }
            context.SaveChanges();

            // =======================
            // Users
            // =======================
            var users = new List<(string Email, string FullName, string Password)>
        {
            ("testuser@example.com", "Test User", "Test@123"),
            ("seconduser@example.com", "Second User", "Test@123")
        };

            foreach (var (email, fullName, password) in users)
            {
                if (!context.Users.Any(u => u.Email == email))
                {
                    var user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        FullName = fullName
                    };
                    userManager.CreateAsync(user, password).Wait();
                }
            }

            // =======================
            // Stories
            // =======================
            var stories = new List<(string Title, string Content)>
        {
            ("My First Story", "This is a sample story to test the blog."),
            ("My Second Story", "This is another sample story.")
        };

            var defaultUser = context.Users.First(); // اختاري المستخدم المناسب
            var defaultCategory = context.Categories.First(); // اختاري الفئة المناسبة

            foreach (var (title, content) in stories)
            {
                if (!context.Stories.Any(s => s.Title == title))
                {
                    context.Stories.Add(new Story
                    {
                        Title = title,
                        Content = content,
                        AuthorId = defaultUser.Id,
                        CategoryId = defaultCategory.Id,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            context.SaveChanges();
        }
    }
}