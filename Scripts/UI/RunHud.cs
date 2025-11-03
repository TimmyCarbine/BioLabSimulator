using Godot;

public partial class RunHud : Control
{
    // Wire these in the editor to Label nodes / Buttons
    [Export] public NodePath DnaLabelPath;
    [Export] public NodePath CatalystLabelPath;
    [Export] public NodePath TimerLabelPath;
    [Export] public NodePath CountdownLabelPath;
    [Export] public NodePath ExtractButtonPath;
    [Export] public NodePath SummaryPanelPath;
    [Export] public NodePath SummaryTextPath;
    [Export] public NodePath CloseSummaryPath;

    private Label _dna;
    private Label _cat;
    private Label _timer;
    private Label _countdown;
    private Button _extract;
    private Control _summaryPanel;
    private RichTextLabel _summaryText;
    private Button _closeSummary;

    [Signal] public delegate void ExtractPressedEventHandler();

    public override void _Ready()
    {
        _dna = GetNode<Label>(DnaLabelPath);
        _cat = GetNode<Label>(CatalystLabelPath);
        _timer = GetNode<Label>(TimerLabelPath);
        _countdown = GetNode<Label>(CountdownLabelPath);
        _extract = GetNode<Button>(ExtractButtonPath);
        _summaryPanel = GetNode<Control>(SummaryPanelPath);
        _summaryText = GetNode<RichTextLabel>(SummaryTextPath);

        _summaryPanel.Visible = false;
        _countdown.Visible = false;

        _extract.Pressed += () => EmitSignal(SignalName.ExtractPressed);

        _closeSummary = GetNodeOrNull<Button>(CloseSummaryPath);
        if (_closeSummary != null)
            _closeSummary.Pressed += () => _summaryPanel.Visible = false;
    }

    // --- Countdown phase ---
    public void ShowCountdown(int seconds)
    {
        _summaryPanel.Visible = false;
        _countdown.Visible = true;
        _countdown.Text = seconds.ToString();
    }

    public void UpdateCountdown(int secondsLeft)
    {
        _countdown.Text = Mathf.Max(0, secondsLeft).ToString();
    }

    // --- Active run phase ---
    public void OnRunStarted(int runSeconds)
    {
        _countdown.Visible = false;
        _extract.Disabled = false;
        UpdateRun(0, 0, runSeconds);
    }

    public void UpdateRun(int dna, int catalyst, int secondsLeft)
    {
        _dna.Text = $"DNA: {dna}";
        _cat.Text = $"Catalyst: {catalyst}";
        _timer.Text = $"{secondsLeft}s";
    }

    public void BumpDna(int dna)
    {
        _dna.Text = $"DNA: {dna}";
        // Optional: tween scale for feedback
    }

    public void BumpCatalyst(int catalyst)
    {
        _cat.Text = $"Catalyst: {catalyst}";
    }

    public void DamageFlash()
    {
        // Simple quick flash of timer text as feedback
        Modulate = new Color(1f, 0.8f, 0.8f, 1f);
        var t = CreateTween();
        t.TweenProperty(this, "modulate", Colors.White, 0.15);
    }

    // --- Summary ---
    public void ShowSummary(int dna, int catalyst, int timeLeft, float timeMult, int finalScore)
    {
        _extract.Disabled = true;
        _summaryPanel.Visible = true;

        _summaryText.Text = $"[center][b]Run Summary[/b]\n" +
            $"DNA: {dna}\nCatalyst: {catalyst}\n" +
            $"Time Left: {timeLeft}s  (x{timeMult:0.00})\n" +
            $"[b]Final Score: {finalScore}[/b][/center]";
    }
}