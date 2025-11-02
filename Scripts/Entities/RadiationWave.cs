using Godot;

public partial class RadiationWave : Node2D
{
    [Export] public float StartRadius = 16f;
    [Export] public float EndRadius = 420f;
    [Export] public float Duration = 2.5f;

    private float _t;

    public override void _Process(double delta)
    {
        _t += (float)delta;
        float k = Mathf.Clamp(_t / Duration, 0f, 1f);
        float radius = Mathf.Lerp(StartRadius, EndRadius, k);

        // Simple collision check vs player (distance within a thin band)
        var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        if (player != null)
        {
            float dist = (player.GlobalPosition - GlobalPosition).Length();
            if (Mathf.Abs(dist - radius) < 12f) // ring thickness
                player.OnHitHazard();
        }

        // Optional: draw ring (if using _Draw) or line2d child
        QueueRedraw();

        if (_t >= Duration) QueueFree();
    }

    public override void _Draw()
    {
        float k = Mathf.Clamp(_t / Duration, 0f, 1f);
        float radius = Mathf.Lerp(StartRadius, EndRadius, k);
        DrawCircle(Vector2.Zero, radius, new Color(1f, 0.98f, 0.74f, 0.5f));
    }
}
