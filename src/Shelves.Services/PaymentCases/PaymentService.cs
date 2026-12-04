using Microsoft.EntityFrameworkCore;
using Shelves.Domain;
using Shelves.Domain.Common;
using Shelves.Domain.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shelves.Services.PaymentCases;

public class PaymentService 
{
    private readonly ShelvesDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private int _normalRate=1;
    private int _abnormalRate = 2;
    public PaymentService(ShelvesDbContext dbContext, IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<decimal> CreatePayment(Guid reservationId)
    {
        await _unitOfWork.StartTransactionAsync();

        try
        {
            var reservation = await _dbContext.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation is null)
                throw new Exception("Reservation not found.");

            if (reservation.ReturnDate is null)
                throw new Exception("Return date is not set.");

            int normalDays =
                (reservation.EndDate.Date - reservation.StartDate.Date).Days;

            int abnormalDays =
                (reservation.ReturnDate.Value.Date - reservation.EndDate.Date).Days;

            abnormalDays = Math.Max(0, abnormalDays);

            decimal totalMoney =
                (normalDays * _normalRate) +
                (abnormalDays * _abnormalRate);

            _dbContext.Payments.Add(new Payment
            {
                ReservationId = reservationId,
                NormalDays = normalDays,
                AbNormalDays = abnormalDays,
                TotalMoney = totalMoney
            });

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return totalMoney;
        }
        catch
        {
            if (_unitOfWork.IsInTransaction)
                await _unitOfWork.RollBackTransactionAsync();

            throw;
        }
    }

}
