using System.Net;
using System.Threading.Tasks;
using Dapper;
using Project1.Entities;
using Project1.Responses;
public class HabitService : IHabitService
{
    private readonly ApplicationDbContext _DBContext;
    public HabitService(ApplicationDbContext DBContext)
    {
        _DBContext = DBContext;
    }

    //Add
    public async Task<Response<string>> AddAsync(Habit model)
    {
        try
        {
               using var context = _DBContext.Connection();
                var query = "insert into Habit (Name, Created_date) values (@Name, @Created_date)";
                var result = await context.ExecuteAsync(query, new
            {
                model.Name,
                model.Created_at
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Habit data not added!")
                : new Response<string>(HttpStatusCode.OK, "Habit data successfully added!");
        }
             catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
    }
    
     //Get all
    public async Task<List<Habit>> GetHabitsAsync()
    {
        using var context = _DBContext.Connection();
        var query = "select * from Habit";
        var Habit = await context.QueryAsync<Habit>(query);
        return Habit.ToList();
    }

    //Get byId
    public async Task<Response<Habit>> GetByIdAsync(int HabitId)
    {
        try
        {
            using var context = _DBContext.Connection();
            var query = "select * from Habit where id = @Id";

            var Habit = await context.QueryFirstOrDefaultAsync<Habit>(query, new
            {
                Id = HabitId
            });

            return Habit == null
                ? new Response<Habit>(HttpStatusCode.NotFound, "Habit not found!")
                : new Response<Habit>(HttpStatusCode.OK, "Habit found!", Habit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<Habit>(HttpStatusCode.InternalServerError, "Internal Service Error");
        }
    }


     // Update
    public async Task<Response<string>> UpdateAsync(Habit model)
    {
        try
        {
            using var context = _DBContext.Connection();

            var query = "update habitlog set Name = @Name, Create_date = @Create_date where id = @Id";

            var result = await context.ExecuteAsync(query, model);

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Habit data not updated!")
                : new Response<string>(HttpStatusCode.OK, "Habit data successfully updated!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


     //Delete
    public async Task<Response<string>> DeleteAsync(int HabitId)
    {
        try
        {
            using var context = _DBContext.Connection();

            var query = "delete from Habit where id = @Id";

            var result = await context.ExecuteAsync(query, new
            {
                Id = HabitId
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Habit data not deleted!")
                : new Response<string>(HttpStatusCode.OK, "Habit data successfully deleted!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


    //turn on  ++++ 
    public async Task<Response<string>> ActivateHabitAsync(int habitId)
    {
         try
        {
            using var context = _DBContext.Connection();

            var query = "Activate  Habit where id = @Id";

            var result = await context.ExecuteAsync(query, new
            {
                Id = habitId
            });

            return result == 0
                ? new Response<string>(HttpStatusCode.InternalServerError, "Habit  not activate!")
                : new Response<string>(HttpStatusCode.OK, "Habit activate successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


    }


 