using Microsoft.AspNetCore.Mvc;
using Project1.Entities;
using Project1.Responses;
using Project1.Controllers;
using Npgsql;
using System.Threading.Tasks;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemController : ControllerBase
    {
        private readonly ITaskItemSetvice _taskItemSetvice;

        public TaskItemController(ITaskItemSetvice service)
        {
            _taskItemSetvice = service;
        }

        [HttpGet]
        public async Task<List<TaskItem>> GetTaskItemsAsync()
        {
            return await _taskItemSetvice.GetTaskItemsAsync();
        }

        [HttpGet("{taskItem:int}")]
        public async Task<Response<TaskItem>> GetHabitByIDAsync(int taskItemId)
        {
            return await _taskItemSetvice.GetTaskItemByIdAsync(taskItemId);
        }

        [HttpPost]
        public async Task<Response<string>> AddAsync(TaskItem model)
        {
            return await _taskItemSetvice.AddAsync(model);
        }

        [HttpPut]
        public async Task<Response<string>> UpdateAsync(TaskItem model)
        {
            return await _taskItemSetvice.UpdateAsync(model);
        }

        [HttpDelete("{habitLogId:int}")]
        public async Task<Response<string>> DeleteAsync(int habitLogId)
        {
            return await _taskItemSetvice.DeleteAsync(habitLogId);
        }
    }
}