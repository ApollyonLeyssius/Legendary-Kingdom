using System;
using UnityEngine;
using UnityEngine.UI;

public class GoldEvents
{
    public event Action<int> onGoldGained;
    public void GoldGained(int gold)
    {
        if (onGoldGained != null)
        {
            onGoldGained(gold);
        }
    }

    public event Action<int> onGoldLost;
    public void GoldChange(int gold)
    {
        if (onGoldGained != null)
        {
            onGoldGained(gold);
        }
    }
}