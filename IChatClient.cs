using System;

namespace TMS.Hubs
{
    /// <summary>
    /// Strongly-typed SignalR client contract for ChatHub.
    /// </summary>
    public interface IChatClient
    {
        void broadcastMessage(string name, string message);
    }
}
