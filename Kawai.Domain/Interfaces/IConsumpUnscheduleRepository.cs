using Kawai.Api.Models;
using Kawai.Domain.DTOs;
using Kawai.Domain.Models;
using Kawai.Domain.Shared;
using System.Data;

namespace Kawai.Domain.Interfaces;

public interface IConsumpUnscheduleRepository
{
    Task<List<ConsumpUnschedule2Dto>> GetAll(RequestParameter param);

   
    Task<ConsumpUnschedule2Dto> GetData(string ConsumptionID);
    Task Create(ConsumpUnschedule consumpunschedule, string userId);
    Task Update(ConsumpUnschedule consumpunschedule, string userId);
    Task Remove(string ConsumptionID, string userId);
    Task<Dictionary<string, object>> Capture(string ConsumptionID);
   
}
