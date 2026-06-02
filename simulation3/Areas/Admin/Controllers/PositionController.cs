using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulation3.Areas.ViewModel.PositionVM;
using simulation3.DAL;
using simulation3.Models;

namespace simulation3.Areas.Admin.Controllers
{ 
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;
        public PositionController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _db.Positions.ToListAsync();
            return View(positions);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddPositionVM addPositionVM)
        {
            if (!ModelState.IsValid)
            { return View(addPositionVM); }

            Position position = new Position()
            {
                Name = addPositionVM.Name,

            };
            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete (int? Id)
        {
            Position position= await _db.Positions.FindAsync (Id);
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public async Task<IActionResult> Restore (int? Id)
        {
            Position position = await _db.Positions.FindAsync(Id);
            position.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM updatePositionVM)
        {
            if (!ModelState.IsValid) 
            { 
                return View(updatePositionVM); 
            }
            Position position = new Position()
            {
                Name = updatePositionVM.Name,
            };
            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
