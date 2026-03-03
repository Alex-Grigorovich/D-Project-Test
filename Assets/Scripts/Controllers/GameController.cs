using UnityEngine;
using Zenject;

public class GameController : MonoBehaviour
{
    [Inject] private IPlayer _player; // Прямое внедрение зависимости

    void Start()
    {
        if (_player == null)
        {
            Debug.LogError("Player dependency not injected!");
            return;
        }

        // Инициализация параметров игрока
        _player.Health = 100;
        _player.Lives = 3;
        _player.Nickname = "John";
        _player.Skills = new string[] { "Skill1", "Skill2", "Skill3" };

        Debug.Log($"Здоровье: {_player.Health}, Ник: {_player.Nickname}");

        // Демонстрация экипировки
        var equipment = _player.Equipment;
        foreach (var item in equipment.Items)
        {
            Debug.Log($"Предмет: {item.Name}");
            if (item is Weapon weapon)
                Debug.Log($"  Патронов: {weapon.Ammo}");
            else if (item is RocketPack rocket)
                Debug.Log($"  Зарядов: {rocket.Charges}");
        }

        // Пример нанесения урона
        _player.TakeDamage(30);
        Debug.Log($"После урона здоровье: {_player.Health}");
    }
}