using Microsoft.AspNetCore.Mvc;
using Project1.Entities;
using Project1.Responses;
using Project1.Controllers;
using System.Threading.Tasks;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitController : ControllerBase
    {
        private readonly IHabitService _habitservice;

        public HabitController(IHabitService service)
        {
            _habitservice = service;
        }

        [HttpGet]
        public async Task<List<Habit>> GetHabitsAsync()
        {
            return await _habitservice.GetHabitsAsync();
        }

        [HttpGet("{habitId:int}")]
        public async  Task<Response<Habit>> GetHabitByIDAsync(int habitId)
        {
            return await _habitservice.GetByIdAsync(habitId);
        }

        [HttpPost]
        public async Task<Response<string>> AddAsync(Habit model)
        {
            return await _habitservice.AddAsync(model);
        }

        [HttpPut]
        public async Task<Response<string>> UpdateAsync(Habit model)
        {
            return  await _habitservice.UpdateAsync(model);
        }

        [HttpDelete("{habitId:int}")]
        public async Task<Response<string>> DeleteAsync(int habitId)
        {
            return await _habitservice.DeleteAsync(habitId);
        }
    }
}
