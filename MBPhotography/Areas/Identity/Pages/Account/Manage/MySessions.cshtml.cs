using MBPhotography.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MBPhotography.Models;

namespace MBPhotography.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class MySessionsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MySessionsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public List<SessionItem> Sessions { get; set; } = new();

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.Email is null)
        {
            return;
        }

        var sessions = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Customer)
            .Include(a => a.SessionType)
            .Include(a => a.Package)
            .Where(a => a.Customer != null && a.Customer.Email == user.Email)
            .OrderBy(a => a.AppointmentDate)
            .Select(a => new SessionItem
            {
                AppointmentDate = a.AppointmentDate,
                StartTime = a.StartTime,
                SessionTypeName = a.SessionType != null ? a.SessionType.Name : "-",
                PackageName = a.Package != null ? a.Package.Name : "-",
                Location = string.IsNullOrWhiteSpace(a.PhotoshootLocation) ? "-" : a.PhotoshootLocation,
                Status = a.Status.ToString()
            })
            .ToListAsync();

        Sessions = sessions
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToList();
    }

    public class SessionItem
    {
        public DateTime AppointmentDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public string SessionTypeName { get; set; } = string.Empty;
        public string PackageName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}