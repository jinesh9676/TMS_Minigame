using System;
using System.Collections.Generic;
using System.Linq;

namespace TMS.Models
{
    public class Cell
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Owner { get; set; }   // player name
        public string Color { get; set; }   // hex or bootstrap color
    }

    public class PlayerState
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public DateTime JoinedAt { get; set; }
    }

    public class GameState
    {
        public const int Size = 10;

        private readonly object _lock = new object();
        private readonly Cell[,] _grid = new Cell[Size, Size];
        private readonly Dictionary<string, PlayerState> _players =
            new Dictionary<string, PlayerState>(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyDictionary<string, PlayerState> Players
        {
            get { lock (_lock) return new Dictionary<string, PlayerState>(_players); }
        }

        public GameState()
        {
            Reset();
        }

        public void Reset()
        {
            lock (_lock)
            {
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                        _grid[x, y] = new Cell { X = x, Y = y, Owner = null, Color = null };

                _players.Clear();
            }
        }

        public void Join(string name, string color)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(color))
                color = "#0d6efd"; // bootstrap primary default

            lock (_lock)
            {
                _players[name] = new PlayerState
                {
                    Name = name,
                    Color = color,
                    JoinedAt = DateTime.UtcNow
                };
            }
        }

        public bool Claim(int x, int y, string playerName, out Cell updated)
        {
            updated = null;
            if (x < 0 || x >= Size || y < 0 || y >= Size) return false;

            lock (_lock)
            {
                if (!_players.TryGetValue(playerName ?? "", out var player)) return false;

                var cell = _grid[x, y];
                cell.Owner = player.Name;
                cell.Color = player.Color;

                updated = new Cell
                {
                    X = cell.X,
                    Y = cell.Y,
                    Owner = cell.Owner,
                    Color = cell.Color
                };
                return true;
            }
        }

        public object Export()
        {
            lock (_lock)
            {
                var cells = new List<Cell>(Size * Size);
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                        cells.Add(new Cell
                        {
                            X = _grid[x, y].X,
                            Y = _grid[x, y].Y,
                            Owner = _grid[x, y].Owner,
                            Color = _grid[x, y].Color
                        });

                return new
                {
                    size = Size,
                    cells,
                    players = _players.Values.OrderBy(p => p.JoinedAt).ToArray()
                };
            }
        }
    }
}
