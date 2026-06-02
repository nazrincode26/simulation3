using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulation3.DAL;
using simulation3.Models;

namespace simulation3.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
           _db= db; 
        }
        public IActionResult Index()
        {
            List<Member> members = _db.Members.Include(m => m.Position).ToList();
            return View(members);
        }
    }
}
