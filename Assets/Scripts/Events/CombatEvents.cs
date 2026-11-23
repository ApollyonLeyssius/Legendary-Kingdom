using System;
using UnityEngine;

public class CombatEvents
{
    public event Action<float, float> onPlayerHealthChanged;

    public void PlayerHealthChanged(float currentHealth, float maxHealth)
    {
        onPlayerHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
