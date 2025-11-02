using Godot;

public partial class HazardSpawner : Node2D
{
    [Export] public PackedScene VirusHazardScene;     // Seeker
    [Export] public PackedScene ToxinCloudScene;      // Area hazard
    [Export] public PackedScene RadiationWaveScene;   // Expanding ring

    [Export] public float SpawnInterval = 5.0f;
    [Export] public float ArenaRadius = 360f;

    [Export] public float VirusWeight = 0.6f;
    [Export] public float ToxinWeight = 0.3f;
    [Export] public float RadiationWeight = 0.1f;

    private float _timer;
    private bool _spawning;

    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        _rng.Randomize();
    }

    public override void _Process(double delta)
    {
        if (!_spawning) return;
        _timer -= (float)delta;
        if (_timer <= 0f)
        {
            _timer = SpawnInterval;
            SpawnWeightedHazard();
        }
    }

    public void SetSpawning(bool on)
    {
        _spawning = on;
        _timer = 0f;
    }

    private void SpawnWeightedHazard()
    {
        float total = VirusWeight + ToxinWeight + RadiationWeight;
        float r = _rng.RandfRange(0f, total);

        Node2D instance = null;
        if ((r -= VirusWeight) <= 0f && VirusHazardScene != null)
            instance = VirusHazardScene.Instantiate<Node2D>();
        else if ((r -= ToxinWeight) <= 0f && ToxinCloudScene != null)
            instance = ToxinCloudScene.Instantiate<Node2D>();
        else if (RadiationWaveScene != null)
            instance = RadiationWaveScene.Instantiate<Node2D>();

        if (instance == null) return;

        AddChild(instance);
        instance.GlobalPosition = RandRingPosition(); // spawn near boundary
    }

    private Vector2 RandRingPosition()
    {
        float angle = _rng.RandfRange(0f, Mathf.Tau);
        float r = ArenaRadius * _rng.RandfRange(0.75f, 1.0f);
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
    }
}