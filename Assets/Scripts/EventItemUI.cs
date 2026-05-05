using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EventItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI noteText;
    [SerializeField] private Button deleteButton;
    

    public void Init(EventRecord ev, Action<EventRecord> onDelete)
    {
        titleText.text = ev.title;
        noteText.text = ev.note;
        deleteButton.onClick.AddListener(() => onDelete(ev));
    }
}