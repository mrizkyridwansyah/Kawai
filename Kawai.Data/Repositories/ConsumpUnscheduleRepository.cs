using Kawai.Api.Models;
using Kawai.Data.SqlConnections;
using Kawai.Domain.DTOs;
using Kawai.Domain.Interfaces;
using Kawai.Domain.Models;
using Kawai.Domain.Shared;
using System.Data;

namespace Kawai.Data.Repositories;

public class ConsumpUnscheduleRepository : IConsumpUnscheduleRepository
{
    private readonly DbExecutor _dbExecutor;

    public ConsumpUnscheduleRepository(DbExecutor dbExecutor)
    {
        _dbExecutor = dbExecutor;
    }

    public async Task<List<ConsumpUnschedule2Dto>> GetAll(RequestParameter param)
    {
        string sp = "SP_WMS_ConsumpUnscheduleByDate_List";
        return (await _dbExecutor.QueryListAsync<ConsumpUnschedule2Dto>(sp, param.ToQueryObject())).ToList();
    }

    public async Task<ConsumpUnschedule2Dto> GetData(string consumptionid)
    {
        string sp = "SP_WMS_ConsumpUnscheduleByDate_GetDetail";
        return await _dbExecutor.QueryFirstOrDefaultAsync<ConsumpUnschedule2Dto>(sp, new { ConsumptionID = consumptionid });
    }

   

    public async Task Create(ConsumpUnschedule consumpunschedule, string userId)
    {
        string sql = @"SP_WMS_ConsumpUnscheduleByDate_Create";
        int i = await _dbExecutor.ExecuteAsync(sql, new
        {
            consumpunschedule.ConsumpDate,
            consumpunschedule.BarcodeNo,
            consumpunschedule.QtyConsump,
            consumpunschedule.Remarks,
            RegisterBy = userId
        });
    }

    public async Task Update(ConsumpUnschedule consumpunschedule, string userId)
    {
        string sql = @"SP_WMS_ConsumpUnscheduleByDate_Update";
        int i = await _dbExecutor.ExecuteAsync(sql, new
        {
            consumpunschedule.ConsumptionID,
            consumpunschedule.ConsumpDate,
            consumpunschedule.BarcodeNo,
            consumpunschedule.QtyConsump,
            consumpunschedule.Remarks,
            UpdateBy = userId
        });
    }

    public async Task Remove(string consumptionid, string userId)
    {
        string sql = "SP_WMS_ConsumpUnscheduleByDate_Delete";
        int i = await _dbExecutor.ExecuteAsync(sql, new { ConsumptionID = consumptionid });
    }

    public async Task<Dictionary<string, object>> Capture(string consumptionid)
    {
        string sp = "SP_WMS_ConsumpUnscheduleByDate_Capture";
        var result = await _dbExecutor.QueryFirstOrDefaultAsync<dynamic>(sp, new { ConsumptionID = consumptionid });

        if (result == null)
            return new Dictionary<string, object>();

        return ((IDictionary<string, object>)result).ToDictionary(k => k.Key, v => v.Value);
    }

    
}
