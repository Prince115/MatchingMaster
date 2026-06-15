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
[RequirePermission(AppModules.Category, "Delete")]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public DeleteModel(ApplicationDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Category Item { get; set; } = new Category();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await _db.Categories.FindAsync(id);
        if (item == null) return NotFound();

        _db.Categories.Remove(item);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Category deleted.";
        return RedirectToPage("Index");
    }
}
