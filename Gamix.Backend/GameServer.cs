using System;
using System.Collections.Generic;
using System.Linq;
using Gamix.Shared.Models;

namespace Gamix.Backend
{
    public class GameServerManager
    {
        private readonly Dictionary<string, Player> _players = new();
        private readonly List<ScoreEntry> _leaderboard = new();

        public Player RegisterPlayer(string username)
        {
            var player = new Player { Username = username };
            _players[player.Id] = player;
            Console.WriteLine($"[Gamix Server] Player connected: {player.Username} ({player.Id})");
            return player;
        }

        public void SubmitScore(string playerId, int newScore)
        {
            if (_players.TryGetValue(playerId, out var player))
            {
                player.Score = Math.Max(player.Score, newScore);

                // Mettre à jour le leaderboard
                _leaderboard.RemoveAll(s => s.PlayerId == playerId);
                _leaderboard.Add(new ScoreEntry
                {
                    PlayerId = player.Id,
                    Username = player.Username,
                    Score = player.Score
                });

                // Trier par score décroissant
                _leaderboard.Sort((a, b) => b.Score.CompareTo(a.Score));

                Console.WriteLine($"[Gamix Server] Score updated for {player.Username}: {player.Score}");
            }
        }

        public IEnumerable<ScoreEntry> GetTopScores(int count = 10)
        {
            return _leaderboard.Take(count);
        }
    }
}



