using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using simulation3.Areas.ViewModel.MemberVM;
using simulation3.DAL;
using simulation3.Models;

namespace simulation3.Areas.Admin.Controllers
{ [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Member> members = await _db.Members
                .Include(e => e.Position)
                .ToListAsync();
            return View(members);
        }

        public async Task<IActionResult>Add()
        {
            ViewBag.Positions=await _db.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddMemberVM addMemberVM)
        {
            if (!ModelState.IsValid) { return View(addMemberVM); }
            Member member = new Member()
            {
                Name = addMemberVM.Name,
                SurName = addMemberVM.SurName,
                Description = addMemberVM.Description,
                PositionId = addMemberVM.PositionId
            };
           

           return View(member);
        }
      
    }
}
