using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Web_Music.Models;

namespace Web_Music.Controllers
{
    public class MusicEventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MusicEventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MusicEvents
        public async Task<IActionResult> Index()
        {
            return View(await _context.MusicEvents.ToListAsync());
        }

        // GET: MusicEvents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var musicEvent = await _context.MusicEvents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (musicEvent == null)
            {
                return NotFound();
            }

            return View(musicEvent);
        }

        // GET: MusicEvents/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MusicEvents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,ImageUrl,Date,Location,Price,Category")] MusicEvent musicEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(musicEvent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(musicEvent);
        }

        // GET: MusicEvents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var musicEvent = await _context.MusicEvents.FindAsync(id);
            if (musicEvent == null)
            {
                return NotFound();
            }
            return View(musicEvent);
        }

        // POST: MusicEvents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ImageUrl,Date,Location,Price,Category")] MusicEvent musicEvent)
        {
            if (id != musicEvent.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(musicEvent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MusicEventExists(musicEvent.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(musicEvent);
        }

        // GET: MusicEvents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var musicEvent = await _context.MusicEvents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (musicEvent == null)
            {
                return NotFound();
            }

            return View(musicEvent);
        }

        // POST: MusicEvents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var musicEvent = await _context.MusicEvents.FindAsync(id);
            if (musicEvent != null)
            {
                _context.MusicEvents.Remove(musicEvent);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MusicEventExists(int id)
        {
            return _context.MusicEvents.Any(e => e.Id == id);
        }
    }
}
