using Godot;

public partial class ToxinCloud : Area2D
{
    [Export] public float LifeSeconds = 12f;
    [Export] public float TickInterval = 0.5f;
    [Export] public int DnaDrainPerTick = 1;

    private float _life;
    private float _tick;

    public override void _Process(double delta)
    {
        _life += (float)delta;
        if (_life >= LifeSeconds) QueueFree();

        _tick += (float)delta;
        if (_tick >= TickInterval)
        {
            _tick = 0f;
            foreach (var body in GetOverlappingBodies())
            {
                if (body is PlayerController p)
                {
                    // DNA drain represented as 'damage' event; RunManager can decide actual penalty
                    p.OnHitHazard();
                    // If you want actual numeric drain here, expose a method on RunManager to modify DNA.
                }
            }
        }
    }
}
