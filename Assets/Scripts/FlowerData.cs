using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FlowerData", menuName = "Calendar/Flower")]
public class FlowerData : ScriptableObject
{
    public string flowerName;
    public Color color;
    public Sprite image;

    // Місяці сезону (1=Січень .. 12=Грудень)
    public List<int> seasonMonths;

    public bool IsInSeason(int month) => seasonMonths.Contains(month);
}