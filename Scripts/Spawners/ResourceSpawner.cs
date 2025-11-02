using Godot;

public partial class ResourceSpawner : Node2D
{
    // Packed scenes for pickups (Area2D-based)
    [Export] public PackedScene DnaPickupScene;
    [Export] public PackedScene CatalystPickupScene;

    // Spawn settings
    [Export] public float DnaClusterInterval = 3.0f;   // seconds between DNA clusters
    [Export] public int DnaPerClusterMin = 3;
    [Export] public int DnaPerClusterMax = 5;

    [Export] public float CatalystChancePerCluster = 0.10f; // 10%
    [Export] public float ArenaRadius = 360f;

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
            _timer = DnaClusterInterval;
            SpawnDnaCluster();
            TrySpawnCatalyst();
        }
    }

    public void SetSpawning(bool on)
    {
        _spawning = on;
        _timer = 0f;
    }

    private void SpawnDnaCluster()
    {
        int count = _rng.RandiRange(DnaPerClusterMin, DnaPerClusterMax);
        Vector2 center = RandInArena();
        for (int i = 0; i < count; i++)
        {
            float angle = _rng.RandfRange(0f, Mathf.Tau);
            float dist = _rng.RandfRange(12f, 32f);
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;
            SpawnPickup(DnaPickupScene, center + offset);
        }
    }

    private void TrySpawnCatalyst()
    {
        if (_rng.Randf() <= CatalystChancePerCluster)
            SpawnPickup(CatalystPickupScene, RandInArena());
    }

    private void SpawnPickup(PackedScene scene, Vector2 pos)
    {
        if (scene == null) return;
        var node = scene.Instantiate<Node2D>();
        AddChild(node);
        node.GlobalPosition = pos;
    }

    private Vector2 RandInArena()
    {
        // Uniform disc sampling
        float r = Mathf.Sqrt(_rng.Randf()) * ArenaRadius;
        float a = _rng.RandfRange(0f, Mathf.Tau);
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
    }
}