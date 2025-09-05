using Microsoft.AspNet.SignalR;
using TMS.Models;

namespace TMS.Hubs
{
    public class BoardHub : Hub<IBoardClient>
    {
        private static readonly GameState _state = new GameState();

        public void join(string name, string color)
        {
            _state.Join(name, color);
            Clients.Caller.state(_state.Export());
            Clients.All.players(_state.Players.Values);
        }

        public void claim(int x, int y, string playerName)
        {
            if (_state.Claim(x, y, playerName, out var updated))
            {
                Clients.All.updateCell(updated);
            }
            else
            {
                Clients.Caller.error("Invalid claim.");
            }
        }

        public void reset()
        {
            _state.Reset();
            Clients.All.state(_state.Export());
        }
    }
}
