using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using IPT102Domain.Model;
using IPT102Domain.Queries;
using IPT102Framework.Extensions;
using IPT101BalgosRepository.Interface;

namespace IPT102Framework.Queries;

public class GetFlightBookingByCode : IGetFlightBookingByCode
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storeProcedureName;
    private readonly IRepository _reposository;

    public GetFlightBookingByCode(IRepository reposository)
    {
        _storeProcedureName = "[dbo].[GetFlightBookingByCode]";
        _reposository = reposository;
    }

    public async Task<FlightBooking?> ExecuteAsync(int code)
    {
        var parameters = code.ToDynamicParameters("Code");
        var data = await _reposository.GetDataAsync<FlightBooking>(_connectionName, _storeProcedureName, parameters);

        return data.FirstOrDefault();
    }
}
