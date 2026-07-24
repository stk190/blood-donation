using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Blood_Donation_Management.Data;
using Blood_Donation_Management.Models;

namespace Blood_Donation_Management.Controllers
{
    public class ReportsController : Controller
    {
        private readonly BloodBankDBContext _context;

        public ReportsController(BloodBankDBContext context)
        {
            _context = context;
        }


        // 1. Filter donors by blood group
        public IActionResult BloodGroup(string group)
        {
            var donors = _context.Donors
                .Where(d => d.BloodGroup == group)
                .ToList();

            ViewBag.Group = group;

            return View(donors);
        }


        // 2. Sort donors by latest donation date
        public IActionResult RecentDonors()
        {
            var donors = _context.Donors
                .OrderByDescending(d => d.LastDonationDate)
                .ToList();

            return View(donors);
        }


        // 3. Donor with total donation count
        public IActionResult DonationSummary()
        {
            var summary = _context.Donors
                .Select(d => new DonationSummaryViewModel
                {
                    Name = d.FullName,
                    BloodGroup = d.BloodGroup,
                    TotalDonations = d.Donations.Count()
                })
                .ToList();

            return View(summary);
        }

        // 4. Total blood collected
        public IActionResult TotalVolume()
        {
            var total = _context.Donations
                .Sum(d => d.VolumeMl);

            ViewBag.Total = total;

            return View();
        }
    }
}