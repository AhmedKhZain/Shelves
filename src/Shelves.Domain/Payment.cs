using System;
using System.Collections.Generic;
using System.Text;

namespace Shelves.Domain
{
    public class Payment : BaseEntity
    {

        public decimal TotalMoney { get; set;} = 0;
        public int NormalDays { get; set;} = 0;
        public int AbNormalDays { get; set;} = 0;

        public Guid ReservationId { get; init;}


        public Payment (decimal)
        { }

    }
}
