using IndyBooks.Services;
using IndyBooks.Models;
using IndyBooks.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace IndyBooks.Tests;

public class SearchTests
{
    private DbContextOptions<IndyBooksDataContext> _dbContextOptions;
    private Repository repository;

    public SearchTests()
    {
         _dbContextOptions = new DbContextOptionsBuilder<IndyBooksDataContext>()
           .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
           .Options;

        using(var context = new IndyBooksDataContext(_dbContextOptions))
        {
            context.Database.EnsureCreated();
            // Seed the in-memory database with test data
            context.Books.AddRange(
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 16m },
            new Book { Id = 2, Title = "To Know These Days", Author = "Hae Jee", Price = 60m },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", Price = 96m },
            new Book { Id = 4, Title = "Two Towers", Author = "J.R.R. Tolkien", Price = 23m }
            );
            context.SaveChanges();
        }
    }
    [Fact]
    public void SaleResultCorrectlyCalculatesPrice()
    {
        // Arrange
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        var price = 101m;
        var sale = 0.20m;
        repository.SaleLimit = 100;
        repository.sale = sale;

        var book = context.Books.Where(b => b.Id == 4).Single();
        book.Price = price;
        context.Books.Update(book);
        context.SaveChanges();

        // Act
        var results = repository.SaleResults.ToList();

        // Assert
        Assert.Equal(results[0].Price, price * sale);
    }
    [Fact]
    public void SearchContainsBooksWithTitleContainingSearchTerm()
    {
        // Arrange
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        var searchVM = new SearchVM { Title = "Great" };

        // Act
        var results = repository.searchResults(searchVM).ToList();

        // Assert
        Assert.Single(results);
        Assert.Equal("The Great Gatsby", results[0].Title);
    }
    
    [Fact]
    public void SearchContainsAllBooksLessThanMaxPrice()
    {
        // Arrange
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        
        var searchVM = new SearchVM { MaxPrice = 20m };

        // Act
        var results = repository.searchResults(searchVM).ToList();

        // Assert
        Assert.Single(results);
        Assert.Equal("The Great Gatsby", results[0].Title);
        Assert.True(results[0].Price <= 20m);
    }


    // ADDED TEST: Filters by Author
    // ADDED TEST: Filters by MinPrice
    // ADDED TEST: Filters by HalfPriceSale
    // ADDED TEST: TotalSalePrice property

    [Fact]
    public void SearchFiltersByAuthorEndingWith()
    {
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        var searchVM = new SearchVM { Author = "Orwell" };

        var results = repository.searchResults(searchVM).ToList();

        Assert.Single(results);
        Assert.Equal("George Orwell", results[0].Author);
    }

    [Fact]
   public void SearchFiltersByMinPrice()
    {
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        
        var searchVM = new SearchVM { MinPrice = 70m, MaxPrice = 1000m };

        var results = repository.searchResults(searchVM).ToList();

        Assert.Single(results);
        Assert.Equal(96m, results[0].Price);
    }

    [Fact]
    public void SearchReturnsDiscountedPricesWhenHalfPriceSaleIsTrue()
    {
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        var searchVM = new SearchVM { HalfPriceSale = true };

        var results = repository.searchResults(searchVM).ToList();

        Assert.Single(results);
        Assert.Equal(48m, results[0].Price);
    }

    [Fact]
    public void TotalSalePriceCorrectlySumsDiscountedBooks()
    {
        using var context = new IndyBooksDataContext(_dbContextOptions);
        repository = new Repository(context);
        
        Assert.Equal(48m, repository.TotalSalePrice);
    }

    
}
