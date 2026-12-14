
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using on_bai_01.Models;

public class ProductController : Controller
{
    private readonly on_bai_01Context _context;

    public ProductController(on_bai_01Context context)
    {
        _context = context;
    }

    // GET: PRODUCTS
    public async Task<IActionResult> Index(string searchString,string sortOder,int page = 1,int pageSize = 5)    
    {
        IQueryable<Product> product = _context.Product;
        if (!string.IsNullOrEmpty(searchString))
        {
            product = product.Where(p => p.Name.ToLower().Contains(searchString.ToLower()));
        }
        ViewBag.searchString = searchString;
         if(sortOder == "tang_dan")
        {
            product=product.OrderBy(p => p.Name);
        }
        if(sortOder == "giam_dan")
        {
            product=product.OrderByDescending(p => p.Name);
        }
        int totalProducts = await product.CountAsync();
        int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
        var productInpage = await product.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var productInpageViewModel = new ProductInPageViewModel
        {
            Products = productInpage,
            CurrentPage = page,
            TotalPages = totalPages,
            SearchString = searchString,
            SortOrder = sortOder
        };
        return View(productInpageViewModel);
    }

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: PRODUCTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Price,CategoryId,Category")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Price,CategoryId,Category")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id))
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
        return View(product);
    }

    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Product
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Product.FindAsync(id);
        if (product != null)
        {
            _context.Product.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int? id)
    {
        return _context.Product.Any(e => e.Id == id);
    }
}
