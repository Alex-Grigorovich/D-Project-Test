using Zenject;

public class EquipmentInitializer : IInitializable
{
    private readonly IEquipment _equipment;
    private readonly Weapon _rifle;
    private readonly Parachute _parachute;
    private readonly RocketPack _rocketPack;

    public EquipmentInitializer(IEquipment equipment,
                                Weapon rifle,
                                Parachute parachute,
                                RocketPack rocketPack)
    {
        _equipment = equipment;
        _rifle = rifle;
        _parachute = parachute;
        _rocketPack = rocketPack;
    }

    public void Initialize()
    {
        _equipment.AddItem(_rifle);
        _equipment.AddItem(_parachute);
        _equipment.AddItem(_rocketPack);
    }
}