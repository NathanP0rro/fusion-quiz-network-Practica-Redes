using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using UnityEngine;

[Serializable]
public class PlayerStats
{
    public int gamesPlayed;
    public int wins;
    public int bestScore;
}
public static class PlayerStatsService
{
    private const string KeyGames = "gamesPlayed";
    private const string KeyWins = "wins";
    private const string KeyBest = "bestScore";

    public static async Task<PlayerStats> LoadAsync()
    {
        var stats = new PlayerStats();
        if (!AccountService.IsSignedIn)
        {
            return stats;
        }

        try
        {
            var keys = new HashSet<string> { KeyGames, KeyWins, KeyBest };
            var data = await CloudSaveService.Instance.Data.Player.LoadAsync(keys);

            if (data.TryGetValue(KeyGames, out var g)) stats.gamesPlayed = g.Value.GetAs<int>();
            if (data.TryGetValue(KeyWins, out var w)) stats.wins = w.Value.GetAs<int>();
            if (data.TryGetValue(KeyBest, out var b)) stats.bestScore = b.Value.GetAs<int>();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Cloud Save load failed: {e.Message}");
        }

        return stats;
    }
    public static async Task<PlayerStats> RecordGameAsync(int finalScore, bool won)
    {
        PlayerStats stats = await LoadAsync();

        stats.gamesPlayed += 1;
        if (won) stats.wins += 1;
        stats.bestScore = Math.Max(stats.bestScore, finalScore);

        if (!AccountService.IsSignedIn)
        {
            return stats;
        }

        try
        {
            var toSave = new Dictionary<string, object>
            {
                { KeyGames, stats.gamesPlayed },
                { KeyWins, stats.wins },
                { KeyBest, stats.bestScore },
            };
            await CloudSaveService.Instance.Data.Player.SaveAsync(toSave);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Cloud Save save failed: {e.Message}");
        }

        return stats;
    }
}