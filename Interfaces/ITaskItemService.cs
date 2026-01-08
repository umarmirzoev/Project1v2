using Dapper;
using Project1.Entities;
using Project1.Responses;
using Npgsql;
namespace Npgsql;

public interface ITaskItemSetvice
{
   Task<List<TaskItem>> GetTaskItemsAsync();
    Task<Response<TaskItem>> GetTaskItemByIdAsync(int TaskItemId);
    Task<Response<string>> AddAsync(TaskItem model); 
    Task<Response<string>> UpdateAsync(TaskItem model); 
    Task<Response<string>> DeleteAsync(int TaskItemId); 

}