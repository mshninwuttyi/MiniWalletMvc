using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniWalletMvc.Database.AppDbContextModels;

namespace MiniWalletMvc.Controllers;

public class WalletsController : Controller
{
    private readonly AppDbContext _context;

    public WalletsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var wallets = await _context.TblWallets
            .AsNoTracking()
            .OrderBy(wallet => wallet.WalletId)
            .ToListAsync();

        return View(wallets);
    }

    public IActionResult Create()
    {
        return View(new TblWallet { Balance = 0m });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TblWallet wallet)
    {
        if (!IsValidWallet(wallet))
        {
            return View(wallet);
        }

        _context.TblWallets.Add(wallet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var wallet = await _context.TblWallets.FindAsync(id);

        if (wallet is null)
        {
            return NotFound();
        }

        return View(wallet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TblWallet wallet)
    {
        if (id != wallet.WalletId)
        {
            return NotFound();
        }

        if (!IsValidWallet(wallet))
        {
            return View(wallet);
        }

        _context.Update(wallet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var wallet = await _context.TblWallets
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.WalletId == id);

        if (wallet is null)
        {
            return NotFound();
        }

        return View(wallet);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var wallet = await _context.TblWallets
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.WalletId == id);

        if (wallet is null)
        {
            return NotFound();
        }

        return View(wallet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var wallet = await _context.TblWallets.FindAsync(id);

        if (wallet is null)
        {
            return NotFound();
        }

        _context.TblWallets.Remove(wallet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool IsValidWallet(TblWallet wallet)
    {
        ModelState.ClearValidationState(nameof(TblWallet));

        if (string.IsNullOrWhiteSpace(wallet.WalletUserName))
        {
            ModelState.AddModelError(nameof(TblWallet.WalletUserName), "Wallet user name is required.");
        }

        if (string.IsNullOrWhiteSpace(wallet.FullName))
        {
            ModelState.AddModelError(nameof(TblWallet.FullName), "Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(wallet.MobileNo))
        {
            ModelState.AddModelError(nameof(TblWallet.MobileNo), "Mobile number is required.");
        }

        if (wallet.Balance < 0)
        {
            ModelState.AddModelError(nameof(TblWallet.Balance), "Balance cannot be negative.");
        }

        return ModelState.IsValid;
    }
}