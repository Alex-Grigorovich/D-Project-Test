using Zenject;

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IPlayer>().To<Player>().AsSingle();
        Container.Bind<IEquipment>().To<Equipment>().AsSingle();

        Weapon rifle = new Weapon("Винтовка", 50);
        Parachute parachute = new Parachute();
        RocketPack rocketPack = new RocketPack(3);

        Container.BindInstance(rifle);
        Container.BindInstance(parachute);
        Container.BindInstance(rocketPack);

        Container.Bind<IInitializable>().To<EquipmentInitializer>().AsSingle();
        Container.Bind<GameController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<DamageSystem>().FromComponentInHierarchy().AsSingle();
    }
}