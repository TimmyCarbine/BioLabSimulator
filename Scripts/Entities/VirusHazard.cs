using Godot;

public partial class VirusHazard : Area2D
{
    [Export] public float Speed = 120f;
    [Export] public float WobbleAmplitude = 60f;
    [Export] public float WobbleFreq = 1.2f;

    private float _t;
    private PlayerController _player;

    public override void _Ready()
    {
        // Either put Player in group "player" or export a NodePath to it
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        BodyEntered += OnBodyEntered;  // <-- works on Area2D
    }

    public override void _Process(double delta)
    {
        if (_player == null) return;

        _t += (float)delta;
        var to = (_player.GlobalPosition - GlobalPosition).Normalized();
        var wobble = to.Rotated(Mathf.Pi * 0.5f) * Mathf.Sin(_t * WobbleFreq) * (WobbleAmplitude / 100f);

        GlobalPosition += (to + wobble).Normalized() * Speed * (float)delta;
    }

    private void OnBodyEntered(Node body)
    {
        if (body is PlayerController p)
        {
            p.OnHitHazard();
            QueueFree();
        }
    }
}
