using System.Collections.Generic;
using System.Linq;

public class Equipment : IEquipment
{
    private List<IItem> _items = new List<IItem>();

    public void AddItem(IItem item)
    {
        _items.Add(item);
    }

    public IReadOnlyList<IItem> Items => _items.AsReadOnly();
}