using Godot;
using System;

public partial class RunManager : Node
{
    // === EDITOR EXPOSED REFERENCES ===
    [Export] public NodePath PlayerPath;
    [Export] public NodePath ResourceSpawnerPath;
    [Export] public NodePath HazardSpawnerPath;
    [Export] public NodePath HudPath;

    // === EDITOIR EXPOSED SETTINGS ===
    [Export] public int BaseRunSeconds = 90;
    [Export] public int CountdownSeconds = 3;

    private PlayerController _player;
    private ResourceSpawner _resourceSpawner;
    private HazardSpawner _hazardSpawner;
    private RunHud _hud;

    private enum RunState { Idle, Countdown, Active, Ended }
    private RunState _state = RunState.Idle;

    private float _timer;
    private int _dna;
    private int _catalyst;

    public override void _Ready()
    {
        _player = GetNode<PlayerController>(PlayerPath);
        _resourceSpawner = GetNode<ResourceSpawner>(ResourceSpawnerPath);
        _hazardSpawner = GetNode<HazardSpawner>(HazardSpawnerPath);
        _hud = GetNode<RunHud>(HudPath);

        // Connect player signals
        _player.DnaCollected += OnDnaCollected;
        _player.CatalystCollected += OnCatalystCollected;
        _player.TookDamage += OnTookDamage;

        // HUD button → extract early
        _hud.ExtractPressed += OnExtractPressed;

        StartRun();
    }

    public void StartRun()
    {
        _dna = 0;
        _catalyst = 0;
        _resourceSpawner.SetSpawning(false);
        _hazardSpawner.SetSpawning(false);
        _hud.ShowCountdown(CountdownSeconds);
        _state = RunState.Countdown;
        _timer = CountdownSeconds;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        switch (_state)
        {
            case RunState.Countdown:
                _timer -= dt;
                _hud.UpdateCountdown(Mathf.CeilToInt(_timer));
                if (_timer <= 0f)
                {
                    _state = RunState.Active;
                    _timer = BaseRunSeconds;
                    _resourceSpawner.SetSpawning(true);
                    _hazardSpawner.SetSpawning(true);
                    _hud.OnRunStarted(BaseRunSeconds);
                }
                break;

            case RunState.Active:
                _timer -= dt;
                _hud.UpdateRun(_dna, _catalyst, Mathf.CeilToInt(_timer));
                if (_timer <= 0f)
                    EndRun(false);
                break;
        }
    }

    private void OnExtractPressed()
    {
        if (_state == RunState.Active)
            EndRun(true);
    }

    private void EndRun(bool extractedEarly)
    {
        _state = RunState.Ended;
        _resourceSpawner.SetSpawning(false);
        _hazardSpawner.SetSpawning(false);

        // Time bonus: +1% per remaining second (rounded down)
        int timeLeft = Mathf.Max(0, Mathf.CeilToInt(_timer));
        float timeMultiplier = 1f + 0.01f * timeLeft;

        // Basic score example (you can refine later)
        int baseScore = _dna;
        int finalScore = Mathf.RoundToInt(baseScore * timeMultiplier);

        _hud.ShowSummary(_dna, _catalyst, timeLeft, timeMultiplier, finalScore);

        // TODO: hand results to Lab layer (SaveManager / GameState singleton)
        // GameState.Instance.AddDNA(_dna);
        // GameState.Instance.AddCatalyst(_catalyst);
    }

    private void OnDnaCollected(int amount)
    {
        _dna += amount;
        _hud.BumpDna(_dna);
    }

    private void OnCatalystCollected(int amount)
    {
        _catalyst += amount;
        _hud.BumpCatalyst(_catalyst);
    }

    private void OnTookDamage()
    {
        _hud.DamageFlash();
        // Example penalty hook: _dna = (int)Mathf.Floor(_dna * 0.9f);
    }
}
