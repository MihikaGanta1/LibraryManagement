using NUnit.Framework;
using LibraryManagement;

namespace LibraryManagement.Tests
{
    public class LibraryTests
    {
        private Library _library;

        [SetUp]
        public void Setup()
        {
            _library = new Library();
        }

        [Test]
        public void AddBook_AddsBookSuccessfully()
        {
            var book = new Book("Clean Code", "Robert Martin", "123");
            _library.AddBook(book);

            Assert.AreEqual(1, _library.Books.Count);
        }

        [Test]
        public void RegisterBorrower_RegistersBorrowerSuccessfully()
        {
            var borrower = new Borrower("John", "CARD001");
            _library.RegisterBorrower(borrower);

            Assert.AreEqual(1, _library.Borrowers.Count);
        }

        [Test]
        public void BorrowBook_MarksBookAsBorrowed()
        {
            var book = new Book("C# Basics", "MS", "456");
            var borrower = new Borrower("Alice", "CARD002");

            _library.AddBook(book);
            _library.RegisterBorrower(borrower);

            _library.BorrowBook("456", "CARD002");

            Assert.IsTrue(book.IsBorrowed);
            Assert.AreEqual(1, borrower.BorrowedBooks.Count);
        }

        [Test]
        public void ReturnBook_MarksBookAsAvailable()
        {
            var book = new Book("ASP.NET", "MS", "789");
            var borrower = new Borrower("Bob", "CARD003");

            _library.AddBook(book);
            _library.RegisterBorrower(borrower);
            _library.BorrowBook("789", "CARD003");

            _library.ReturnBook("789", "CARD003");

            Assert.IsFalse(book.IsBorrowed);
            Assert.AreEqual(0, borrower.BorrowedBooks.Count);
        }
    }
}
