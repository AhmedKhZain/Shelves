using Microsoft.EntityFrameworkCore;
using Shelves.Domain;
using Shelves.Domain.Common;
using Shelves.Domain.Persistence;
using Shelves.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shelves.Services.BookUseCase
{
    public class BookService : IBookService
    {

        private readonly ShelvesDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        public BookService(ShelvesDbContext dbContext)
        {
            _dbContext = dbContext;
            _unitOfWork = dbContext;
        }

        public async Task  <ResultOf<Book>> AddBook(string title, string description, int totalCopies, decimal reservationPricePerDay, Guid? authrId)
        {
            Book book = new Book(title, description, totalCopies, reservationPricePerDay, authrId);
            if (await _dbContext.Books.AnyAsync(b => b.Title == title) )
            {
                return Error.Validation(code: "BookService.AddBook.Foundthesametitle", message: $"Book with the same title {title} already exists.");
            }
            try 
            {
                await _unitOfWork.StartTransactionAsync();

                _dbContext.Books.Add(book);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return book;
            } 
            catch 
            { 
            if(_unitOfWork.IsInTransaction)
                {
                    await _unitOfWork.RollBackTransactionAsync();
                }
                throw;
            }
           
        }

        public async Task<ResultOf<Book>> DeleteBook(Guid id)
        {
           Book? book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                return Error.NotFound(code: "BookService.DeleteBook.NotFound", message: $"Book with id {id} not found.");
            }

            try
            {
                await _unitOfWork.StartTransactionAsync();

                _dbContext.Books.Remove(book);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return book;
            }
            catch
            {
                if (_unitOfWork.IsInTransaction)
                {
                    await _unitOfWork.RollBackTransactionAsync();
                }
                throw;
            }
         
        }

        public async Task<ResultOf<List<Book>>> GetAll(string? title = null, string? description = null, int pageNum = 0, int pageSize = 12)
        {
            var query = _dbContext.Books.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(e => e.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(description))
                query = query.Where(e => e.Description.Contains(description));




            var books = await query
                        .Skip(pageNum * pageSize).Take(pageSize)
                        .ToListAsync();

            if (books.Count == 0)
                return Error.NotFound(code: "BookService.GetAll.NotFound");

            return books;

        }

        public async Task<ResultOf<Book>> GetBookById(Guid id)
        {
            var book = await _dbContext.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                return Error.NotFound(code: "BookService.GetBookById.NotFound", message: $"Book with id {id} not found.");
            }
            return book;
        }


        public async Task<ResultOf<Book>> UpdateBook(Guid id, string title, string description, int totalCopies, decimal reservationPricePerDay)
        {
            Book? book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                return Error.NotFound(code: "BookService.UpdateBook.NotFound", message: $"Book with id {id} not found.");
            }
            try
            {
                await _unitOfWork.StartTransactionAsync();
                int number = totalCopies - book.TotalCopies;

                book.Title = title;
                book.Description = description;
                book.TotalCopies = totalCopies;
                book.CurrentAvailableCopies += number;
                book.ReservationPricePerDay = reservationPricePerDay;

                
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return book;
            }
            catch
            {
                if (_unitOfWork.IsInTransaction)
                {
                    await _unitOfWork.RollBackTransactionAsync();
                }
                throw;
            }
           
        }
    }
}
