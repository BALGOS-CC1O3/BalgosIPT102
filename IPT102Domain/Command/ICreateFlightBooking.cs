using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102Domain.Model;
namespace IPT102Domain.Command
{
    public interface ICreateFlightBooking
    {
        Task<bool> ExecuteAsync(FlightBooking model);

    }
}
