using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DayCell : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayNumber;
    [SerializeField] private Sprite          todayHighlight;
    [SerializeField] private Sprite          todayEventHighlight;
    [SerializeField] private Sprite          normalSprite;
    [SerializeField] private Transform       dotsContainer;
    [SerializeField] private Image           dotPrefab;
    [SerializeField] private Sprite          eventCube;
    [SerializeField] private Button          button;

    [Header("Кольори виділення")]
    private Color selectedColor = Color.black; //#CACACA
    private Color normalColor   = new Color(0.80f, 0.80f, 0.80f, 1f); //#676767

    private Image cellImage;

    private static DayCell currentSelected;
    

    private void Awake()
    {
        cellImage = GetComponent<Image>();
    }

    public void InitEmpty()
    {
        dayNumber.text     = "";
        button.interactable = false;
        cellImage.color    = new Color(0, 0, 0, 0);
    }

    public void InitDay(int day, List<FlowerData> flowers,
                        bool hasEvent, bool isToday, Action onClick)
    {
        dayNumber.text = day.ToString();
        cellImage.sprite = normalSprite;
        cellImage.color  = normalColor;

        if (isToday)             cellImage.sprite = todayHighlight;
        if (hasEvent)            cellImage.sprite = eventCube;
        if (isToday && hasEvent) cellImage.sprite = todayEventHighlight;


        foreach (Transform child in dotsContainer) Destroy(child.gameObject);
        int show = Mathf.Min(flowers.Count, 3);
        for (int i = 0; i < show; i++)
        {
            Image dot = Instantiate(dotPrefab, dotsContainer);
            dot.color = flowers[i].color;
        }
        


        button.onClick.AddListener(() =>
        {
            Select();
            onClick?.Invoke();
        });
    }

    private void Select()
    {

        if (currentSelected != null && currentSelected != this)
            currentSelected.Deselect();

        currentSelected  = this;
        cellImage.color  = selectedColor;
        dayNumber.color  = Color.white;
    }

    private void Deselect()
    {
        cellImage.color = normalColor;
        dayNumber.color = Color.black;
    }
}