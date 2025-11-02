using Godot;

public partial class Pickup : Area2D
{
    [Export] public int Amount = 1;              // DNA=1, Catalyst=1 (you can make Catalyst worth 10 in scoring if preferred)
    [Export] public bool IsCatalyst = false;     // false=DNA, true=Catalyst

    // Optional visual pulse speed
    [Export] public float PulseSpeed = 1.5f;

    private float _t;

    public override void _Process(double delta)
    {
        _t += (float)delta * PulseSpeed;
        float s = 1f + 0.04f * Mathf.Sin(_t);
        Scale = new Vector2(s, s);
        Rotation += 0.25f * (float)delta; // gentle rotation
    }

    private void OnBodyEntered(Node body)
    {
        if (body is PlayerController player)
        {
            if (IsCatalyst) player.OnPickedCatalyst(Amount);
            else player.OnPickedDNA(Amount);

            QueueFree();
        }
    }

    public override void _Ready()
    {
        // Connect Area2D body_entered in code (or wire in the editor)
        BodyEntered += OnBodyEntered;
    }
}