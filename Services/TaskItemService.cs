using System.Net;
using System.Threading.Tasks;
using Dapper;
using Project1.Entities;
using Project1.Responses;
namespace Npgsql;

public class TaskItemService(ApplicationDbContext DBcontext) : ITaskItemSetvice
{

    public readonly ApplicationDbContext _DBcontext = DBcontext;


    //add
    public async Task<Response<string>> AddAsync(TaskItem model)
    {
        try
        {
             using var context = _DBcontext.Connection();
            var query = "insert into TaskItem (Title, Description) values (@Title, @Description)";

            var result =  await context.ExecuteAsync(query, new
            {
               model.Title,
               model.Description
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "TaskItem data not added!")
                : new Response<string>(HttpStatusCode.OK, "TaskItem data successfully added!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
        }

    //delete
    public async Task<Response<string>> DeleteAsync(int TaskItemId)
    {
        try
        {
            using var context = _DBcontext.Connection();

            var query = "delete from TaskItem where id = @Id";

            var result = await context.ExecuteAsync(query, new
            {
                Id = TaskItemId
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "TaskItem data not deleted!")
                : new Response<string>(HttpStatusCode.OK, "TaskItem data successfully deleted!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        } 
    }
        
    

     //Get ById
    public async Task<Response<TaskItem>> GetTaskItemByIdAsync(int TaskItemId)
    {
         try
        {
            using var context = _DBcontext.Connection();
            var query = "select * from TaskItem where id = @Id";

            var TaskItem = await context.QueryFirstOrDefaultAsync<TaskItem>(query, new
            {
                Id = TaskItemId
            });

            return TaskItem == null
                ? new Response<TaskItem>(HttpStatusCode.NotFound, "TaskItem not found!")
                : new Response<TaskItem>(HttpStatusCode.OK, "TaskItem found!", TaskItem);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<TaskItem>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
    
        
    }

    //Get all
    public async Task<List<TaskItem>> GetTaskItemsAsync()
    {
        using var context = _DBcontext.Connection();
        var query = "select * from TaskItem";
        var TaskItem = await context.QueryAsync<TaskItem>(query);
        return TaskItem.ToList();
    }
    
    //Update
    public async Task<Response<string>> UpdateAsync(TaskItem model)
    {
             try
        {
            using var context = _DBcontext.Connection();

            var query = "update TaskItem set Title = @Title, Description = @Description where id = @Id";

            var result = await context.ExecuteAsync(query, model);

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "TaskItem data not updated!")
                : new Response<string>(HttpStatusCode.OK, "TaskItem data successfully updated!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}