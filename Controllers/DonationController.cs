using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Blood_Donation_Management.Data;
using Blood_Donation_Management.Models;

namespace Blood_Donation_Management.Controllers
{
    public class DonationController : Controller
    {
        private readonly BloodBankDBContext _context;

        public DonationController(BloodBankDBContext context)
        {
            _context = context;
        }



        public async Task<IActionResult> Index()
        {
            var donations = await _context.Donations
                .Include(d => d.Donor)
                .ToListAsync();

            return View(donations);
        }



        public IActionResult Create()
        {
            ViewBag.Donors = _context.Donors.ToList();
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(Donation donation)
        {
            if(ModelState.IsValid)
            {
                _context.Donations.Add(donation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Donors = _context.Donors.ToList();
            return View(donation);
        }
    }
}