using Microsoft.AspNetCore.Mvc;
using Project1.Entities;
using Project1.Responses;
using Project1.Controllers;
using System.Threading.Tasks;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitLogController : ControllerBase
    {
        private readonly IHabitLogService _habitLogservice;

        public HabitLogController(IHabitLogService service)
        {
            _habitLogservice = service;
        }

        [HttpGet]
        public async  Task<List<HabitLog>> GetHabitsAsync()
        {
            return await _habitLogservice.GetHabitLogsAsync();
        }

        [HttpGet("{habitLogId:int}")]
        public async Task<Response<HabitLog>> GetHabitByIDAsync(int habitLogId)
        {
            return await _habitLogservice.GetHabitLogByIdAsync(habitLogId);
        }

        [HttpPost]
        public async Task<Response<string>> AddAsync(HabitLog model)
        {
            return await _habitLogservice.AddAsync(model);
        }

        [HttpPut]
        public async Task<Response<string>> UpdateAsync(HabitLog model)
        {
            return await _habitLogservice.UpdateAsync(model);
        }

        [HttpDelete("{habitLogId:int}")]
        public async Task<Response<string>> DeleteAsync(int habitLogId)
        {
            return await _habitLogservice.DeleteAsync(habitLogId);
        }
    }
}