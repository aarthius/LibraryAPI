using LibraryAPI.Controllers;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Tests
{
    public class BooksControllerTests
    {
        private LibraryDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new LibraryDbContext(options);
        }

        // Test 1 - Get all books returns empty list initially
        [Fact]
        public async Task GetBooks_ReturnsEmptyList_WhenNoBooks()
        {
            var context = GetInMemoryContext();
            var controller = new BooksController(context);

            var result = await controller.GetBooks();

            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(result.Value);
            Assert.Empty(books);
        }

        // Test 2 - Get all books returns correct count
        [Fact]
        public async Task GetBooks_ReturnsAllBooks_WhenBooksExist()
        {
            var context = GetInMemoryContext();
            context.Books.AddRange(
                new Book { Title = "Book One", Author = "Author One", AvailableCopies = 3 },
                new Book { Title = "Book Two", Author = "Author Two", AvailableCopies = 5 }
            );
            await context.SaveChangesAsync();

            var controller = new BooksController(context);
            var result = await controller.GetBooks();

            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(result.Value);
            Assert.Equal(2, books.Count());
        }

        // Test 3 - Get book by valid ID returns correct book
        [Fact]
        public async Task GetBook_ReturnsBook_WhenValidId()
        {
            var context = GetInMemoryContext();
            var book = new Book { Title = "Test Book", Author = "Test Author", AvailableCopies = 2 };
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var controller = new BooksController(context);
            var result = await controller.GetBook(book.BookId);

            var returnedBook = Assert.IsType<Book>(result.Value);
            Assert.Equal("Test Book", returnedBook.Title);
        }

        // Test 4 - Get book by invalid ID returns NotFound
        [Fact]
        public async Task GetBook_ReturnsNotFound_WhenInvalidId()
        {
            var context = GetInMemoryContext();
            var controller = new BooksController(context);

            var result = await controller.GetBook(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // Test 5 - Create book adds it to database
        [Fact]
        public async Task PostBook_CreatesBook_Successfully()
        {
            var context = GetInMemoryContext();
            var controller = new BooksController(context);
            var newBook = new Book { Title = "New Book", Author = "New Author", AvailableCopies = 4 };

            var result = await controller.PostBook(newBook);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var book = Assert.IsType<Book>(createdResult.Value);
            Assert.Equal("New Book", book.Title);
            Assert.Equal(1, await context.Books.CountAsync());
        }

        // Test 6 - Delete book removes it from database
        [Fact]
        public async Task DeleteBook_RemovesBook_WhenValidId()
        {
            var context = GetInMemoryContext();
            var book = new Book { Title = "To Delete", Author = "Some Author", AvailableCopies = 1 };
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var controller = new BooksController(context);
            await controller.DeleteBook(book.BookId);

            Assert.Equal(0, await context.Books.CountAsync());
        }

        // Test 7 - Delete book with invalid ID returns NotFound
        [Fact]
        public async Task DeleteBook_ReturnsNotFound_WhenInvalidId()
        {
            var context = GetInMemoryContext();
            var controller = new BooksController(context);

            var result = await controller.DeleteBook(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}