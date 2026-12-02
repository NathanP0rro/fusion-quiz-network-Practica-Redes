using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class StatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private PlayerStats _stats;
    private bool _hasStats;

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        Refresh();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    public async void Refresh()
    {
        if (!AccountService.IsSignedIn)
        {
            _hasStats = false;
            label.text = string.Empty;
            return;
        }

        PlayerStats loaded = await PlayerStatsService.LoadAsync();
        if (this == null) return;

        _stats = loaded;
        _hasStats = true;
        Render();
    }

    private void OnLocaleChanged(Locale locale)
    {
        if (_hasStats) Render();
    }

    private void Render()
    {
        label.text = UiText.Get("Stats_Summary", _stats.gamesPlayed, _stats.wins, _stats.bestScore);
    }
}
