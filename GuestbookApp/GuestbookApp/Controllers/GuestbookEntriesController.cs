using System.Threading.Tasks;
using Guestbook.Data;
using GuestbookApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuestbookApp.Controllers
{
    // class contains all variables and methods related to guestbook entries with get set

    public class GuestbookEntriesController : Controller
    {
        private readonly GuestbookContext _context;
        public GuestbookEntriesController(GuestbookContext context)
        {
            _context = context;
        }
        // GET: GuestbookEntries
        public async Task<IActionResult> Index()
        {
            return View(await _context.GuestbookEntries.ToListAsync());
        }
        // GET: GuestbookEntries/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: GuestbookEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Message")] GuestbookEntry guestbookEntry)
        {
            if (ModelState.IsValid)
            {
                guestbookEntry.CreatedAt = System.DateTime.Now;
                _context.Add(guestbookEntry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(guestbookEntry);
        }
    }
}
