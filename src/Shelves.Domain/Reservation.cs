namespace Shelves.Domain;

public class Reservation : BaseEntity
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public Guid BookId { get; set; }
    public Guid ClientId { get; set; }
    

    public enum ReturnStatus
    {
        OnTime,
        Late1To3Days,
        Late4To7Days,
        VeryLate
    }
    public ReturnStatus CurrentReturnStatus { get; set; }
        = ReturnStatus.OnTime;

    public bool IsReturned { get; set; } = false; // false = not returned, true = returned

    public Reservation( DateTime endDate, Guid bookId, Guid clientId)
    {
        StartDate = DateTime.Now;
        EndDate = endDate;
        BookId = bookId;
        ClientId = clientId;
    }
}
