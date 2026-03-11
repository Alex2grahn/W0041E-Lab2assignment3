public class ItemBuilder
{
    private string prefix = "";
    private string type = "";
    private string suffix = "";

    private bool hasDamage = false;
    private float damage = 0f;

    private bool hasMagic = false;
    private float magic = 0f;

    public ItemBuilder SetPrefix(string value)
    {
        prefix = value;
        return this;
    }

    public ItemBuilder SetType(string value)
    {
        type = value;
        return this;
    }

    public ItemBuilder SetSuffix(string value)
    {
        suffix = value;
        return this;
    }

    public ItemBuilder SetDamage(float value)
    {
        hasDamage = true;
        damage = value;
        return this;
    }

    public ItemBuilder SetMagic(float value)
    {
        hasMagic = true;
        magic = value;
        return this;
    }

    public Item BuildItem()
    {
        Item item = new Item();

        item.Prefix = prefix;
        item.Type = type;
        item.Suffix = suffix;

        item.HasDamage = hasDamage;
        item.Damage = damage;

        item.HasMagic = hasMagic;
        item.Magic = magic;

        return item;
    }
}