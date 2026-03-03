public abstract class Item : IItem
{
    public string Name { get; protected set; }

    protected Item(string name)
    {
        Name = name;
    }
}