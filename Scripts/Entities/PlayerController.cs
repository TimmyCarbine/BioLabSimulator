using System;
using Godot;

public partial class PlayerController : CharacterBody2D
{
    // === CONSTANTS ===
    private const float ZERO_THRESHOLD = 0.001f;

    // === EDITOIR EXPOSED SETTINGS ===
    [Export] public float MoveSpeed = 300f;
    [Export] public float Acceleration = 200f;
    [Export] public float Drag = 0.85f;
    [Export] public float DashImpulse = 600f;
    [Export] public float DashCooldown = 2.0f;
    [Export] public float ArenaRadius = 380f;
    [Export] public bool UseCircularBounds = true;
    [Export] public float MembranePush = 120f;

    // Visual Feedback (Optional)
    [Export] public NodePath GlowSpritePath;
    private Node _glowNode;

    // Signals -> RunManager / HUD can connect
    [Signal] public delegate void DnaCollectedEventHandler(int amount);
    [Signal] public delegate void CatalystCollectedEventHandler(int amount);
    [Signal] public delegate void TookDamageEventHandler();

    private Vector2 _input;
    private float _dashTimer = 0f;

    public override void _Ready()
    {
        if (GlowSpritePath != null && !GlowSpritePath.IsEmpty)
            _glowNode = GetNodeOrNull<CanvasItem>(GlowSpritePath);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        // --- Input ---
        _input = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Vector2 desiredVel = _input.Normalized() * MoveSpeed;

        // --- Acceleration / Drag ---
        Vector2 vel = Velocity;
        if (_input.LengthSquared() > ZERO_THRESHOLD)
            vel = vel.MoveToward(desiredVel, Acceleration * dt);
        else
            vel *= Mathf.Pow(Drag, dt * 60f); // Framerate-compensated drag

        // --- Dash ---
        _dashTimer -= dt;
        if ((Input.IsActionJustPressed("dash") || Input.IsActionJustPressed("ui_accept")) && _dashTimer <= 0f)
        {
            if (_input.LengthSquared() > ZERO_THRESHOLD)
            {
                vel += _input.Normalized() * DashImpulse;
                _dashTimer = DashCooldown;
                PulseGlow(1.12f); // tiny visual pop
            }
        }

        Velocity = vel;
        MoveAndSlide();

        // --- Soft Membrane Bounds (optional circular arena) ---
        if (UseCircularBounds)
        {
            var pos = GlobalPosition;
            if (pos.Length() > ArenaRadius)
            {
                Vector2 normal = pos.Normalized();
                GlobalPosition = normal * ArenaRadius;
                Velocity -= normal * MembranePush * dt; // gental pushback
            }
        }
    }

    private async void PulseGlow(float mul)
    {
        if (_glowNode is Node2D n2d)
        {
            var orig = n2d.Scale;
            n2d.Scale = orig * mul;
            await ToSignal(GetTree().CreateTimer(0.2f), "timeout");
            n2d.Scale = orig;
        }
        else if (_glowNode is Control ctl)
        {
            var orig = ctl.Scale;      // Control has Scale in Godot 4
            ctl.Scale = orig * mul;
            await ToSignal(GetTree().CreateTimer(0.2f), "timeout");
            ctl.Scale = orig;
        }
        // else: no visual pulse target assigned
    }

    // --- Called by pickups / hazards via signals or direct call ---
    public void OnPickedDNA(int amount) => EmitSignal(SignalName.DnaCollected, amount);
    public void OnPickedCatalyst(int amount) => EmitSignal(SignalName.CatalystCollected, amount);
    public void OnHitHazard() => EmitSignal(SignalName.TookDamage); // Optional: temporary flicker, brief slow, etc
}