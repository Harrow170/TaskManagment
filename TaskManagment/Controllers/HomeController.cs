using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TaskManagment.Models;
using Microsoft.AspNetCore.SignalR;
using TaskManagment.Data;
using TaskManagment.Hubs;

namespace TaskManagment.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskDbContext _context;
        private readonly IHubContext<TaskHub> _hubContext;

        public HomeController(TaskDbContext context, IHubContext<TaskHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddTask([FromBody] TaskModel task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveUpdate", task);
            return Ok();
        }
    }
}
