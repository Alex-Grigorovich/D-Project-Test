public class Medkit : Item
{
    public int HealAmount { get; private set; }

    public Medkit(string name, int healAmount) : base(name)
    {
        HealAmount = healAmount;
    }
}