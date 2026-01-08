using System.Net;
using Dapper;
using Project1.Entities;
using Project1.Responses;
public class HabitLogService : IHabitLogService
{
    private readonly ApplicationDbContext _DBcontext;
    public HabitLogService(ApplicationDbContext DBcontext)
    {
        _DBcontext =DBcontext;
    }
    //Add
    public async Task<Response<string>> AddAsync(HabitLog model)
    {
        try
        {
            using var context = _DBcontext.Connection();
            var query = "insert into HabitLog (Date, IsCompleted) values (@Date, @IsCompleted)";

            var result =  context.Execute(query, new
            {
                model.date,
                model.IsCompleted
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "HabitLog data not added!")
                : new Response<string>(HttpStatusCode.OK, "HabitLog data successfully added!");
        }
             catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
    }
    //Get all
    public async Task<List<HabitLog>> GetHabitLogsAsync()
    {
        using var context = _DBcontext.Connection();
        var query = "select * from HabitLog";
        var HabitLog = await  context.QueryAsync<HabitLog>(query);
        return HabitLog.ToList();
    }
    //Get byId
    public async Task<Response<HabitLog>> GetHabitLogByIdAsync(int HabitLogId)
    {
        try
        {
            using var context = _DBcontext.Connection();
            var query = "select * from HabitLog where id = @Id";

            var HabitLog = await context.QueryFirstOrDefaultAsync<HabitLog>(query, new
            {
                Id = HabitLogId
            });

            return  HabitLog == null
                ? new Response<HabitLog>(HttpStatusCode.NotFound, "HabitLog not found!")
                : new Response<HabitLog>(HttpStatusCode.OK, "HabitLog found!", HabitLog);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<HabitLog>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
    }
    // Update
    public async Task<Response<string>> UpdateAsync(HabitLog model)
    {
        try
        {
            using var context = _DBcontext.Connection();

            var query = "update habitlog set Date = @Date, IsCompleted = @Iscopmleted where id = @Id";

            var result = await context.ExecuteAsync(query, model);

            return result  == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "HabitLog data not updated!")
                : new Response<string>(HttpStatusCode.OK, "HabitLog data successfully updated!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    //Delete
    public async Task<Response<string>> DeleteAsync(int HabitLogId)
    {
        try
        {
            using var context = _DBcontext.Connection();

            var query = "delete from HabitLog where id = @Id";

            var result = await context.ExecuteAsync(query, new
            {
                Id = HabitLogId
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "HabitLog data not deleted!")
                : new Response<string>(HttpStatusCode.OK, "HabitLog data successfully deleted!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


}