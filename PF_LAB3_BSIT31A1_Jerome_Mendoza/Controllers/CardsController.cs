using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_JeromeMendoza.Data;
using PF_LAB3_BSIT31A1_Jerome_Mendoza.Models;

namespace PF_LAB3_BSIT31A1_Jerome_Mendoza.Controllers
{
    [Authorize]
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;

        public CardsController(GreedDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public async Task<IActionResult> Index(
            string searchString,
            string rarityFilter,
            string sortOrder,
            int pageNumber = 1)
        {
            int pageSize = 6; // Number of cards per page

            // Sorting parameters for view
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["RaritySortParm"] = sortOrder == "Rarity" ? "rarity_desc" : "Rarity";

            // Base query
            var cardsQuery = from c in _context.Cards
                             select c;

            // Apply search
            if (!string.IsNullOrEmpty(searchString))
            {
                cardsQuery = cardsQuery.Where(c => c.Name.Contains(searchString));
            }

            // Apply rarity filter
            if (!string.IsNullOrEmpty(rarityFilter))
            {
                cardsQuery = cardsQuery.Where(c => c.Rarity == rarityFilter);
            }

            // Distinct rarity values for the dropdown
            ViewBag.RarityList = await _context.Cards
                .Select(c => c.Rarity)
                .Distinct()
                .ToListAsync();

            // Keep current values so the view can remember them
            ViewData["CurrentSearch"] = searchString;
            ViewData["CurrentFilter"] = rarityFilter;

            // Sorting logic
            cardsQuery = sortOrder switch
            {
                "name_desc" => cardsQuery.OrderByDescending(c => c.Name),
                "Rarity" => cardsQuery.OrderBy(c => c.Rarity),
                "rarity_desc" => cardsQuery.OrderByDescending(c => c.Rarity),
                _ => cardsQuery.OrderBy(c => c.Name) // default
            };

            // Use PaginatedList helper
            var pagedCards = await PaginatedList<Card>.CreateAsync(
                cardsQuery.AsNoTracking(),
                pageNumber,
                pageSize
            );

            return View(pagedCards);
        }

        // GET: Cards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        // GET: Cards/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Rarity,ImageUrl")] Card card)
        {
            if (ModelState.IsValid)
            {
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards.FindAsync(id);
            if (card == null)
            {
                return NotFound();
            }
            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Rarity,ImageUrl")] Card card)
        {
            if (id != card.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(card.Id))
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
            return View(card);
        }

        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CardExists(int id)
        {
            return _context.Cards.Any(e => e.Id == id);
        }
    }
}
