using System;
using UnityEngine;

public class SeasonManagerNow : MonoBehaviour
{
    [Header("Дані квітів")]
    [SerializeField] private FlowerData[] flowers;
    [NonSerialized] public bool[] flowerEnabled;

    [Header("Now in season")]
    [SerializeField] private Transform nowContent;       // Vertical Layout Group
    [SerializeField] private SeasonItemUI nowItemPrefab;    // префаб для "зараз"

    // ──────────────────────────────────────────────

    private void Start()
    {
        flowerEnabled = new bool[flowers.Length];
        for (int i = 0; i < flowerEnabled.Length; i++) flowerEnabled[i] = true;
        Refresh();
    }

    public void Refresh()
    {
        ClearContent(nowContent);

        DateTime today = DateTime.Today;
        
        int i = 0;

        foreach (var flower in flowers)
        {
            SeasonStatus status = GetStatus(i,flower, today, out string label);
            i++;
            if (status == SeasonStatus.InSeason)
            {
                var item = Instantiate(nowItemPrefab, nowContent);
                item.Init(flower, label);
            }
        }
    }

    public void NewMonth(DateTime today)
    {
        ClearContent(nowContent);
        int i = 0;
        foreach (var flower in flowers)
        {
            SeasonStatus status = GetStatus(i,flower, today, out string label);
            i++;
            if (status == SeasonStatus.InSeason)
            {
                var item = Instantiate(nowItemPrefab, nowContent);
                item.Init(flower, label);
            }
        }
    }

    // ──────────────────────────────────────────────

    private enum SeasonStatus { InSeason, OffSeason }

    private SeasonStatus GetStatus(int i ,FlowerData flower, DateTime today, out string label)
    {
        if (flowerEnabled[i] && flower.IsInSeason(today.Month))
        {
            label="";
            return SeasonStatus.InSeason;
        }

        label = "";
        return SeasonStatus.OffSeason;
    }

    private void ClearContent(Transform content)
    {
        foreach (Transform child in content)
            if(child.tag!="dont_destroy") 
                Destroy(child.gameObject);
    }
}