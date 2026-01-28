using IPT102Domain.Command;
using IPT102Domain.Model;
using IPT102Framework.Extensions;
using IPT101BalgosRepository.Interface;
namespace IPT102Framework.Command
{
    public class DeleteFlightBooking : IDeleteFlightBooking
    {
        private readonly string _connectionName = "DefaultConnection";
        private readonly string _storedProcedureName;
        private readonly IRepository _reposository;

        public DeleteFlightBooking(IRepository reposository)
        {
            _storedProcedureName = "[dbo].[DeleteBooking]";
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
