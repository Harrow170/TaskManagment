using Microsoft.AspNetCore.SignalR;
using TaskManagment.Models;

namespace TaskManagment.Hubs
{
    public class TaskHub : Hub
    {
        public async Task SendTaskUpdate(TaskModel task)
        {
            await Clients.All.SendAsync("ReceiveTaskUpdate", task);
        }
    }
}
