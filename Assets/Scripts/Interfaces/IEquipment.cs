using System.Collections.Generic;

public interface IEquipment
{
    void AddItem(IItem item);
    IReadOnlyList<IItem> Items { get; }
}