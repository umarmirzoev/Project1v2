using Dapper;
using Project1.Entities;
using Project1.Responses;
using Npgsql;

public interface IHabitService
{
    Task<List<Habit>> GetHabitsAsync();
    Task<Response<Habit>> GetByIdAsync(int HabitId);
    Task<Response<string>> AddAsync(Habit model);
    Task<Response<string>> UpdateAsync(Habit model);
    Task<Response<string>> DeleteAsync(int HabitId);
    Task<Response<string>> ActivateHabitAsync(int habitId);
}