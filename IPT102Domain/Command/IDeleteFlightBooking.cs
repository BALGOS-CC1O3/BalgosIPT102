using IPT102Domain.Command;
using IPT102Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPT102Domain.Command
{
    public interface IDeleteFlightBooking
    {
        Task<bool> ExecuteAsync(FlightBooking model);

    }
}
