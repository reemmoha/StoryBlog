using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryBlog.Data;
using StoryBlog.Models;

    namespace StoryBlog.Controllers
    {
        public class StoryController : Controller
        {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StoryController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
            public async Task<IActionResult> Index()
            {
                var stories = await _context.Stories
                    .Include(s => s.Author)
                    .Include(s => s.Category)
                    .OrderByDescending(s => s.CreatedAt)
                    .ToListAsync();

                return View(stories);
            }

            [AllowAnonymous]
            public async Task<IActionResult> Details(int id)
            {
                var story = await _context.Stories
                    .Include(s => s.Author)
                    .Include(s => s.Category)
                    .Include(s => s.Comments)
                        .ThenInclude(c => c.User)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (story == null)
                    return NotFound();

                return View(story);
            }

        [Authorize]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Story story)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(story);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            story.AuthorId = user.Id;
            story.CreatedAt = DateTime.Now;

            _context.Stories.Add(story);
            await _context.SaveChangesAsync();

            // Load navigation properties for Partial
            await _context.Entry(story).Reference(s => s.Author).LoadAsync();
            await _context.Entry(story).Reference(s => s.Category).LoadAsync();

            return PartialView("_StoryCardPartial", story);
        }



    }
}
