using Godot;

public partial class Part2BuilderUI : Control
{
    private Label resultLabel;
    private Button buildButton;

    public override void _Ready()
    {
        GD.Print("Part2BuilderUI Ready");

        resultLabel = GetNode<Label>("Layout/ResultLabel");
        buildButton = GetNode<Button>("Layout/BuildButton");

        buildButton.Pressed += OnBuildButtonPressed;
    }

    private void OnBuildButtonPressed()
    {
        GD.Print("Build button pressed");

        ItemBuilder builder = new ItemBuilder();

        string prefix = Pick(new string[] { "", "Ancient", "Cursed", "Holy", "Fine" });
        string type = Pick(new string[] { "Sword", "Staff", "Dagger", "Hammer" });
        string suffix = Pick(new string[] { "", "of Fire", "of Frost", "of Doom", "of Light" });

        builder.SetPrefix(prefix);
        builder.SetType(type);
        builder.SetSuffix(suffix);

        if (GD.Randf() > 0.5f)
        {
            float damageValue = GD.Randf() * 50f;
            builder.SetDamage(damageValue);
        }

        if (GD.Randf() > 0.5f)
        {
            float magicValue = GD.Randf() * 25f;
            builder.SetMagic(magicValue);
        }

        Item item = builder.BuildItem();
        resultLabel.Text = item.GetDescription();
    }

    private string Pick(string[] values)
    {
        int randomIndex = (int)(GD.Randi() % (uint)values.Length);
        string chosenValue = values[randomIndex];
        return chosenValue;
    }
}