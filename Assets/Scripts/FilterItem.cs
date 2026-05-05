using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FilterItem : MonoBehaviour
{
    [SerializeField] private Image flowerImage;
    [SerializeField] private TextMeshProUGUI flowerName;
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image background;

    [Header("Color")]
    [SerializeField] private Color activeColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    public void Init(FlowerData data, bool isOn, Action<bool> onChange)
    {
        flowerImage.sprite = data.image;
        flowerName.text = data.flowerName;

        Color c = data.color;
        c.a = 1f;
        flowerName.color = c;

        toggle.isOn = isOn;
        UpdateVisual(isOn);

        toggle.onValueChanged.AddListener(v =>
        {
            UpdateVisual(v);
            onChange(v);
        });
    }

    private void UpdateVisual(bool isOn)
    {
        if (background != null)
            background.color = isOn ? activeColor : inactiveColor;

        if (flowerImage != null)
            flowerImage.color = isOn ? Color.white : new Color(1f, 1f, 1f, 0.4f);
    }
}