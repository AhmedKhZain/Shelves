using Shelves.Domain;
using Shelves.Domain.Persistence;
using Shelves.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Shelves.Domain.Common;
using Shelves.Services.PaymentCases;

namespace Shelves.Services.ReservationUseCase
{
    public class ReservationService : IReservationService
    {
        private readonly ShelvesDbContext _context;
        private readonly PaymentService _paymentService;
        private readonly IUnitOfWork _unitOfWork;
        public ReservationService(ShelvesDbContext context, PaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
            _unitOfWork = context;
        }

        public async Task<ResultOf<Reservation>> AddReservation(Guid clientId, Guid bookId, DateTime endDate)
        {
            var reservation = new Reservation(endDate,bookId, clientId);

            if (reservation.StartDate >= reservation.EndDate)
            {
                return Error.Failure("End date must be in the future.");
            }

            var clientExists = await _context.Clients
                .AnyAsync(c => c.Id == clientId);

            if (!clientExists)
            {
                return Error.Failure("Client is not available.");
            }

            try
            {
                await _unitOfWork.StartTransactionAsync();

                var affectedRows = await _context.Books
                    .Where(b => b.Id == bookId && b.CurrentAvailableCopies > 0)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            b => b.CurrentAvailableCopies,
                            b => b.CurrentAvailableCopies - 1));

                if (affectedRows == 0)
                {
                    await _unitOfWork.RollBackTransactionAsync();
                    return Error.Failure("Book is not available for reservation.");
                }

                _context.Reservations.Add(reservation);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return reservation;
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

        public async Task<ResultOf<List<Reservation>>> GetAllReservations(int pageNum = 0, int pageSize = 12)
        {
            var reservations = await _context.Reservations.OrderBy(r => r.StartDate).Skip(pageNum * pageSize).Take(pageSize).ToListAsync();
            return reservations;
        }

        public async Task<ResultOf<List<Reservation>>> GetAllReservationsByBookId(Guid bookId, int pageNum = 0, int pageSize = 12)
        {
            var reservations = await _context.Reservations.Where(r => r.BookId == bookId).OrderBy(r => r.StartDate).Skip(pageNum * pageSize).Take(pageSize).ToListAsync();
           return reservations;
        }

        public async Task<ResultOf<Reservation>> GetReservationById(Guid id)
        {
            var reservation = await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null)
            {
                return Error.NotFound("Reservation not found");
            }
            return reservation;
        }

        public async Task<ResultOf<List<Reservation>>> GetReservationsByClientId(Guid clientId, int pageNum = 0, int pageSize = 12)
        {
            var reservations = await _context.Reservations.Where(r => r.ClientId == clientId).OrderBy(r => r.StartDate).Skip(pageNum * pageSize).Take(pageSize).ToListAsync();
            return reservations;
        }

        public async Task<ResultOf<(Reservation Reservation, decimal TotalMoney)>> ReturnReservation(Guid id)
        {
            var reservation = await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                return Error.NotFound("Reservation not found");
            }

          await _unitOfWork.StartTransactionAsync();
            try
            {
                var updatedRows = await _context.Books
                    .Where(b => b.Id == reservation.BookId)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            b => b.CurrentAvailableCopies,
                            b => b.CurrentAvailableCopies + 1));
                reservation.ReturnDate = DateTime.UtcNow;

              
                reservation.IsReturned = true;
               decimal   payment = await _paymentService.CreatePayment(reservation.Id);
                ///////////////////////////////////////////
                if (updatedRows == 0)
                {
                    await _unitOfWork.RollBackTransactionAsync();

                    return Error.NotFound("Book not found");
                }

                await _unitOfWork.CommitTransactionAsync();

                return (reservation, payment);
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
