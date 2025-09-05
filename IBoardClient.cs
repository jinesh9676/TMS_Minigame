using TMS.Models;

namespace TMS.Hubs
{
    /// <summary>
    /// Strongly-typed SignalR client contract for BoardHub (Grid Claim game).
    /// </summary>
    public interface IBoardClient
    {
        void state(object gameState);
        void players(object players);
        void updateCell(Cell cell);
        void error(string message);
    }
}
