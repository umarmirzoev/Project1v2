using Dapper;
using Project1.Entities;
using Project1.Responses;
using Npgsql;

public interface IHabitLogService
{
    Task<List<HabitLog>> GetHabitLogsAsync();
    Task<Response<HabitLog>> GetHabitLogByIdAsync(int HabitLogId);
    Task<Response<string>> AddAsync(HabitLog model);
    Task<Response<string>> UpdateAsync(HabitLog model);
    Task<Response<string>> DeleteAsync(int HabitLogId);
   


}