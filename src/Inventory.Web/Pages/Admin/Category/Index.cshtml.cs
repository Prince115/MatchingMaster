using Inventory.Domain.Entities;
using Inventory.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Inventory.Web.Filters;
using Inventory.Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Pages.Admin.Categories;

[Authorize]
[RequirePermission(AppModules.Category, "View")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Category> Items { get; set; } = new List<Category>();

    public async Task OnGetAsync()
    {
        Items = await _db.Categories.AsNoTracking().OrderBy(c => c.SortOrder).ToListAsync();
    }
}
