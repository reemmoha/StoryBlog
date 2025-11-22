using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StoryBlog.Models;

namespace StoryBlog.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Story");
        }

    }
}
