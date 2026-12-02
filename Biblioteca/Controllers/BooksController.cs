using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Controllers;

public class BooksController : Controller
{
    private readonly BibliotecaContext _context;

    public BooksController(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? authorId, int? pageNumber)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["TitleSortParm"] = sortOrder == "title" ? "title_desc" : "title";
        ViewData["AuthorSortParm"] = sortOrder == "author" ? "author_desc" : "author";
        ViewData["PriceSortParm"] = sortOrder == "price" ? "price_desc" : "price";
        ViewData["YearSortParm"] = string.IsNullOrEmpty(sortOrder) ? "year_asc" : "";

        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentAuthor"] = authorId;

        ViewData["AuthorID"] = new SelectList(
            _context.Author.OrderBy(a => a.LastName).Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }),
            "ID", "FullName", authorId);

        var books = _context.Book.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            books = books.Where(b => b.Title.Contains(searchString));
        }

        if (authorId.HasValue)
        {
            books = books.Where(b => b.AuthorID == authorId.Value);
        }

        books = sortOrder switch
        {
            "title" => books.OrderBy(b => b.Title),
            "title_desc" => books.OrderByDescending(b => b.Title),
            "author" => books.OrderBy(b => b.Author.LastName).ThenBy(b => b.Author.FirstName),
            "author_desc" => books.OrderByDescending(b => b.Author.LastName).ThenByDescending(b => b.Author.FirstName),
            "price" => books.OrderBy(b => b.Price),
            "price_desc" => books.OrderByDescending(b => b.Price),
            "year_asc" => books.OrderBy(b => b.Year),
            _ => books.OrderByDescending(b => b.Year)
        };

        var projected = books.Select(b => new BookListItem(
            b.ID,
            b.Title,
            b.Author.FirstName + " " + b.Author.LastName,
            b.Genre != null ? b.Genre.Name : "",
            b.Price,
            b.Orders.Count()
        ));

        int pageSize = 9;
        return View(await PaginatedList<BookListItem>.CreateAsync(projected, pageNumber ?? 1, pageSize));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Orders)
                .ThenInclude(o => o.Customer)
            .FirstOrDefaultAsync(m => m.ID == id);

        if (book == null) return NotFound();

        return View(book);
    }

    public IActionResult Create()
    {
        ViewData["AuthorID"] = new SelectList(_context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }), "ID", "FullName");
        ViewData["ID"] = new SelectList(_context.Genre, "ID", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,Title,AuthorID,ID,Price,Year")] Book book)
    {
        ModelState.Remove("Author");
        ModelState.Remove("Genre");
        ModelState.Remove("Orders");

        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["AuthorID"] = new SelectList(_context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }), "ID", "FullName", book.AuthorID);
        ViewData["ID"] = new SelectList(_context.Genre, "ID", "Name", book.ID);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Book.FindAsync(id);
        if (book == null) return NotFound();

        ViewData["AuthorID"] = new SelectList(_context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }), "ID", "FullName", book.AuthorID);
        ViewData["ID"] = new SelectList(_context.Genre, "ID", "Name", book.ID);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,Title,AuthorID,ID,Price,Year")] Book book)
    {
        if (id != book.ID) return NotFound();

        ModelState.Remove("Author");
        ModelState.Remove("Genre");
        ModelState.Remove("Orders");

        if (ModelState.IsValid)
        {
            _context.Update(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["AuthorID"] = new SelectList(_context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }), "ID", "FullName", book.AuthorID);
        ViewData["ID"] = new SelectList(_context.Genre, "ID", "Name", book.ID);
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (book == null) return NotFound();

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Book.FindAsync(id);
        if (book != null) _context.Book.Remove(book);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}