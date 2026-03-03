using System;
using UnityEngine;

public class Player : IPlayer
{
    public int Health { get; set; }
    public int Lives { get; set; }
    public string Nickname { get; set; }
    public string[] Skills { get; set; }
    public IEquipment Equipment { get; private set; }

    // Инжектируем Equipment через конструктор (Dependency Injection)
    public Player(IEquipment equipment)
    {
        Equipment = equipment;
    }

    // Дополнительные методы для управления игроком...
    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Lives--;
            if (Lives > 0) Health = 100; // респawn с полным здоровьем
            else Debug.Log("Game Over");
        }
    }
}