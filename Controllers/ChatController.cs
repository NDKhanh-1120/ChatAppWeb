using ChatAppWeb.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChatAppWeb.Controllers
{
    public class ChatController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Pass the receiverId when linking to this view
        public IActionResult Index(string receiverId)
        {
            ViewBag.ReceiverId = receiverId;
            ViewBag.Users = _userManager.Users.ToList();
            return View();
        }

    }
}
