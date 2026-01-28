using System.Data;
using Dapper;
using IPT102Domain.Model;

namespace IPT102Framework.Extensions
{
    public static class FlightBookingExtension
    {
        public static DynamicParameters ToFlightBookingDynamicParameters(this FlightBooking model)
        {
            var p = new DynamicParameters();

            p.Add("@Id", model.Id, DbType.Int32, ParameterDirection.Input);
            p.Add("@FirstName", model.FirstName, DbType.String, ParameterDirection.Input);
            p.Add("@LastName", model.LastName, DbType.String, ParameterDirection.Input);
            p.Add("@Email", model.Email, DbType.String, ParameterDirection.Input);
            p.Add("@Phone", model.Phone, DbType.String, ParameterDirection.Input);

            return p;
        }
    }
}
