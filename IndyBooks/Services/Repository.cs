using IndyBooks.Models;
using IndyBooks.ViewModels;

namespace IndyBooks.Services;

public class Repository
{
    private IndyBooksDataContext _db;

    public Repository(IndyBooksDataContext db)
    {
        _db = db;
    }   
    //Property to return ALL Books on sale (price greater than 90) with the price reduced by 50%
    public decimal sale{ get; set; } = 0.5m; //percentage off for the sale
    public int SaleLimit { get;set; } = 90; // the item price above this amount will be on sale
    //TODO: complete the SaleResults property to show reduced-priced books
    public IEnumerable<Book> SaleResults => _db.Books
                .Where(b => b.Price > SaleLimit)
                .Select(b => new Book {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price * sale
                }).ToList();

    public decimal TotalSalePrice => SaleResults.Sum(b => b.Price);
    //TODO: complete method to return search results based on the given SearchVM criteria
    public IEnumerable<Book> searchResults(SearchVM searchVM) {
            IQueryable<Book> foundBooks = _db.Books; // start with entire collection

            //Filter the collection using the non-empty Title Field as noted
            if (searchVM.Title != null && searchVM.Title.Trim().Length > 0)
            {
                //Filter the collection by Title which "contains" the given string
                foundBooks = foundBooks
                             .Where(b => b.Title.Contains(searchVM.Title))
                             .OrderBy(b => b.Title);
                             
            }

            if (searchVM.Author != null && searchVM.Author.Trim().Length > 0)
            {
                foundBooks = foundBooks
                            .Where(b => b.Author.EndsWith(searchVM.Author))
                            .OrderBy(b => b.Title);
            }

            if (searchVM.MinPrice > 0 || searchVM.MaxPrice > 0)
            {
                foundBooks = foundBooks
                    .Where(b => b.Price >= searchVM.MinPrice && b.Price <= searchVM.MaxPrice);
            }

            if (searchVM.HalfPriceSale)
            {
                foundBooks = foundBooks.Where(b => b.Price > SaleLimit);

                return foundBooks.ToList().Select(b => new Book {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price * sale
                });
            }
            return foundBooks.ToList();
    }   

};     


