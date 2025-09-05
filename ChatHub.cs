using Microsoft.AspNet.SignalR;

namespace TMS.Hubs
{
    public class ChatHub : Hub<IChatClient>
    {
        public void Send(string name, string message)
        {
            // Broadcast message to all connected clients
            Clients.All.broadcastMessage(name, message);
        }
    }
}
