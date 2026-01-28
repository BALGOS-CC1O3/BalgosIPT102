using IPT102Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace IPT102Domain.Queries
{
    public interface IGetFlightBookingByCode
    {
    Task<FlightBooking?> ExecuteAsync(int code);


    }
}
