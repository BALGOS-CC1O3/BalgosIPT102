using IPT102Domain.Command;
using IPT102Domain.Model;
using IPT101BalgosRepository.Interface;
using IPT102Framework.Extensions;
using System;
using System.Threading.Tasks;   

namespace IPT102Framework.Command
{
    public class CreateFlightBooking : ICreateFlightBooking
    {
        private readonly string _connectionName = "DefaultConnection";
        private readonly string _storedProcedureName;
        private readonly IRepository _reposository;

        public CreateFlightBooking(IRepository reposository)
        {
            _storedProcedureName = "[dbo].[CreateBooking]";
            _reposository = reposository;
        }

        public async Task<bool> ExecuteAsync(FlightBooking model)
        {
            var p = model.ToFlightBookingDynamicParameters();
            return await _reposository.SaveDataAsync(
                _connectionName,
                _storedProcedureName,
                p
            );
        }
    }
}
