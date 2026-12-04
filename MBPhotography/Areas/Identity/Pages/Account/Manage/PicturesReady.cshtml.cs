using MBPhotography.Data;
using MBPhotography.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MBPhotography.Models;

namespace MBPhotography.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class PicturesReadyModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PicturesReadyModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public List<ReadySessionItem> ReadySessions { get; set; } = new();

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.Email is null)
        {
            return;
        }

        ReadySessions = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Customer)
            .Include(a => a.SessionType)
            .Include(a => a.Package)
            .Where(a => a.Customer != null && a.Customer.Email == user.Email)
            .Where(a => a.Status == AppointmentStatus.Completed)
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => new ReadySessionItem
            {
                AppointmentDate = a.AppointmentDate,
                SessionTypeName = a.SessionType != null ? a.SessionType.Name : "-",
                PackageName = a.Package != null ? a.Package.Name : "-",
                Location = string.IsNullOrWhiteSpace(a.PhotoshootLocation) ? "-" : a.PhotoshootLocation
            })
            .ToListAsync();
    }

    public class ReadySessionItem
    {
        public DateTime AppointmentDate { get; set; }
        public string SessionTypeName { get; set; } = string.Empty;
        public string PackageName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}