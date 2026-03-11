public class Item
{
    public string Prefix = "";
    public string Type = "";
    public string Suffix = "";

    public bool HasDamage = false;
    public float Damage = 0f;

    public bool HasMagic = false;
    public float Magic = 0f;

    public string GetName()
    {
        string name = "";

        if (Prefix != null && Prefix != "")
        {
            name = name + Prefix + " ";
        }

        if (Type != null && Type != "")
        {
            name = name + Type;
        }
        else
        {
            name = name + "Item";
        }

        if (Suffix != null && Suffix != "")
        {
            name = name + " " + Suffix;
        }

        name = name.Trim();

        return name;
    }

    public string GetDescription()
    {
        string description = GetName();

        if (HasDamage)
        {
            string damageText = Damage.ToString("0.0");
            description = description + " | Damage: " + damageText;
        }

        if (HasMagic)
        {
            string magicText = Magic.ToString("0.0");
            description = description + " | Magic: " + magicText;
        }

        return description;
    }
}