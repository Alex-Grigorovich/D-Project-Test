using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class DamageSystem : MonoBehaviour
{
    [Inject] private IPlayer _player;
    [Inject] private IEquipment _equipment;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _player?.TakeDamage(10);
            Debug.Log($"Текущее здоровье: {_player?.Health}");
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            _equipment?.AddItem(new Medkit("Аптечка", 50));
            Debug.Log("Аптечка добавлена!");
        }
    }
}