using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SeasonManager : MonoBehaviour
{
    [Header("Дані квітів")]
    [SerializeField] private FlowerData[] flowers;

    [Header("Now in season")]
    [SerializeField] private Transform nowContent;       // Vertical Layout Group
    [SerializeField] private SeasonItemUI nowItemPrefab;    // префаб для "зараз"

    [Header("Coming soon")]
    [SerializeField] private Transform soonContent;      // Vertical Layout Group
    [SerializeField] private SeasonItemUI soonItemPrefab;   // префаб для "скоро"
    [SerializeField]private TextMeshProUGUI when;

    [Header("Налаштування")]
    [SerializeField] private int weeksAhead = 2;

    // ──────────────────────────────────────────────

    private void Start() => Refresh();

    public void Refresh()
    {
        ClearContent(nowContent);
        ClearContent(soonContent);

        DateTime today = DateTime.Today;

        foreach (var flower in flowers)
        {
            SeasonStatus status = GetStatus(flower, today, out string label);

            if (status == SeasonStatus.InSeason)
            {
                var item = Instantiate(nowItemPrefab, nowContent);
                item.Init(flower, label);
            }
            else if (status == SeasonStatus.ComingSoon)
            {
                when.text = weeksAhead <= 1 ? "Coming soon:" : $"Season starts in next {weeksAhead} weeks:";
                var item = Instantiate(soonItemPrefab, soonContent);
                item.Init(flower, label);
            }
        }
    }

    // ──────────────────────────────────────────────

    private enum SeasonStatus { InSeason, ComingSoon, OffSeason }

    private SeasonStatus GetStatus(FlowerData flower, DateTime today, out string label)
    {
        if (flower.IsInSeason(today.Month))
        {
            label="";
            return SeasonStatus.InSeason;
        }

        for (int d = 1; d <= weeksAhead * 7; d++)
        {
            DateTime future = today.AddDays(d);
            if (flower.IsInSeason(future.Month))
            {
                label = d <= 7 ? $"In {d} days" : $"In {weeksAhead} weeks";
                return SeasonStatus.ComingSoon;
            }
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