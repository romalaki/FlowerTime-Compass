using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CalendarManager : MonoBehaviour
{
    // ─────────────────────────────────────────────
    //  Inspector
    // ─────────────────────────────────────────────

    [Header("Дані квітів")]
    [SerializeField] private FlowerData[] flowers;

    [Header("Календарна сітка")]
    [SerializeField] private Transform daysGrid;       // Grid 7 колонок
    [SerializeField] private DayCell dayCellPrefab;
    [SerializeField] private TextMeshProUGUI monthLabel;  // "February 2025"
    [SerializeField] private Button prevMonthBtn;
    [SerializeField] private Button nextMonthBtn;
    [SerializeField] private TextMeshProUGUI season;
    [SerializeField] private SeasonManagerNow seasonManager;
    
    [Header("Layout")]
    [SerializeField] private VerticalLayoutGroup verticalLayoutGroup;    

    [Header("Фільтр")]
    [SerializeField] private Transform filterContent;  // ScrollRect Content
    [SerializeField] private FilterItem filterItemPrefab;
    [SerializeField] private SeasonManagerNow seasonManagerNow;

    [Header("Панель деталей дня")]
    [SerializeField] private GameObject dayDetailPanel;
    [SerializeField] private TextMeshProUGUI dayDetailDate;
    [SerializeField] private TextMeshProUGUI dayDetailSeason;
    [SerializeField] private Transform dayDetailEvents;  // список подій
    [SerializeField] private EventItemUI eventItemPrefab;
    [SerializeField] private Button addEventBtn;

    [Header("Форма додавання події")]
    [SerializeField] private GameObject addEventPanel;
    [SerializeField] private TMP_InputField eventTitleInput;
    [SerializeField] private TMP_InputField eventNoteInput;
    [SerializeField] private TextMeshProUGUI addEventDateLabel;
    [SerializeField] private Button saveEventBtn;
    [SerializeField] private Button cancelEventBtn;

    // ─────────────────────────────────────────────
    //  Стан
    // ─────────────────────────────────────────────

    private int currentMonth;
    private int currentYear;
    private DateTime today;
    private DateTime selectedDate;

    private bool[] flowerEnabled;          // фільтр
    private EventList eventList = new EventList();

    private const string EVENTS_KEY = "CalendarEvents";
    private string[] MONTH_NAMES = {
        "January","February","March","April","May","June",
        "July","August","September","October","November","December"
    };

    // ─────────────────────────────────────────────
    //  Init
    // ─────────────────────────────────────────────

    private void Start()
    {
        today = DateTime.Today;
        currentMonth = today.Month;
        currentYear = today.Year;

        flowerEnabled = new bool[flowers.Length];
        for (int i = 0; i < flowerEnabled.Length; i++) flowerEnabled[i] = true;

        LoadEvents();
        BuildFilterList();

        prevMonthBtn.onClick.AddListener(() => ChangeMonth(-1));
        nextMonthBtn.onClick.AddListener(() => ChangeMonth(1));
        addEventBtn.onClick.AddListener(OpenAddEventForm);
        saveEventBtn.onClick.AddListener(SaveEvent);
        cancelEventBtn.onClick.AddListener(() => addEventPanel.SetActive(false));

        dayDetailPanel.SetActive(false);
        addEventPanel.SetActive(false);

        RebuildCalendar();
    }

    // ─────────────────────────────────────────────
    //  Календар
    // ─────────────────────────────────────────────

    private void DebugLayout()
    {
        if(verticalLayoutGroup.spacing <= 39)
            verticalLayoutGroup.spacing += 1;
        else
        {
            verticalLayoutGroup.spacing -= 1;
        }
    }

    private void ChangeMonth(int delta)
    {
        DebugLayout();
        
        currentMonth += delta;

        if (currentMonth > 12) { currentMonth = 1; currentYear++; }
        if (currentMonth < 1) { currentMonth = 12; currentYear--; }

        seasonManager.NewMonth(new DateTime(currentYear, currentMonth, 1));


        if (currentMonth<=3 ) {
            season.text = "Early spring";
        } 
        else if (currentMonth <= 5) {
            season.text = "Spring"; 
        }
        else if (currentMonth <= 7)
        {
            season.text = "Late spring";
        }
        else if (currentMonth <= 9)
        {
            season.text = "Summer";
        }
        else if (currentMonth <= 11)
        {
            season.text = "autumn";
        }
        else
        {
            season.text = "All year";
        }

            RebuildCalendar();
    }

    public void RebuildCalendar()
    {
        // Очистити сітку
        foreach (Transform child in daysGrid)
            Destroy(child.gameObject);

        monthLabel.text = $"{MONTH_NAMES[currentMonth - 1]} {currentYear}";

        DateTime firstDay = new DateTime(currentYear, currentMonth, 1);
        int daysInMonth = DateTime.DaysInMonth(currentYear, currentMonth);

        // Зсув: Monday=0 ... Sunday=6
        int startOffset = ((int)firstDay.DayOfWeek + 6) % 7;

        // Порожні клітинки на початку
        for (int i = 0; i < startOffset; i++)
            Instantiate(dayCellPrefab, daysGrid).InitEmpty();

        // Клітинки днів
        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(currentYear, currentMonth, d);
            var cell = Instantiate(dayCellPrefab, daysGrid);

            // Квіти у сезоні для цього дня
            List<FlowerData> active = GetActiveFlowers(currentMonth);

            // Події цього дня
            bool hasEvent = eventList.events.Any(e =>
                e.day == d && e.month == currentMonth && e.year == currentYear);

            bool isToday = date.Date == today.Date;

            cell.InitDay(d, active, hasEvent, isToday, () => OpenDayDetail(date));

        }
    }

    private List<FlowerData> GetActiveFlowers(int month)
    {
        var result = new List<FlowerData>();
        for (int i = 0; i < flowers.Length; i++)
            if (flowerEnabled[i] && flowers[i].IsInSeason(month))
                result.Add(flowers[i]);
        return result;
    }

    // ─────────────────────────────────────────────
    //  Деталі дня
    // ─────────────────────────────────────────────

    private void OpenDayDetail(DateTime date)
    {
        selectedDate = date;
        dayDetailPanel.SetActive(true);
        dayDetailDate.text = $"{date.Day} {MONTH_NAMES[date.Month - 1]}";

        // Квіти у сезоні
        List<FlowerData> seasonal = GetActiveFlowers(date.Month);
        if (seasonal.Count > 0)
            dayDetailSeason.text = "Give a boyquete of " + seasonal[0].name;
        else
            dayDetailSeason.text = "There are no flowers in season.";

        // Список подій
        foreach (Transform child in dayDetailEvents) { 
            if(child.tag != "dont_destroy")
                Destroy(child.gameObject); 
        }


        var dayEvents = eventList.events.Where(e =>
            e.day == date.Day && e.month == date.Month && e.year == date.Year).ToList();

        if (dayEvents.Count <= 0)
        {
            dayDetailPanel.SetActive(false);
            return;
        }


        foreach (var ev in dayEvents)
        {
            var item = Instantiate(eventItemPrefab, dayDetailEvents);
            item.Init(ev, DeleteEvent);
        }
    }

    // ─────────────────────────────────────────────
    //  Додавання / видалення події
    // ─────────────────────────────────────────────

    private void OpenAddEventForm()
    {
        addEventPanel.SetActive(true);
        addEventDateLabel.text = $"{selectedDate.Day} {MONTH_NAMES[selectedDate.Month - 1]}";
        eventTitleInput.text = "";
        eventNoteInput.text = "";
    }

    private void SaveEvent()
    {
        string title = eventTitleInput.text.Trim();
        if (string.IsNullOrEmpty(title)) return;

        var ev = new EventRecord(
            selectedDate.Day, selectedDate.Month, selectedDate.Year,
            title, eventNoteInput.text.Trim());

        eventList.events.Add(ev);
        PersistEvents();

        addEventPanel.SetActive(false);
        OpenDayDetail(selectedDate); // оновити панель
        RebuildCalendar();
    }

    private void DeleteEvent(EventRecord ev)
    {
        eventList.events.Remove(ev);
        PersistEvents();
        OpenDayDetail(selectedDate);
        RebuildCalendar();
    }

    // ─────────────────────────────────────────────
    //  Фільтр
    // ─────────────────────────────────────────────

    private void BuildFilterList()
    {

        for (int i = 0; i < flowers.Length; i++)
        {
            int idx = i;
            var item = Instantiate(filterItemPrefab, filterContent);
            item.Init(flowers[i], flowerEnabled[i], isOn =>
            {
                flowerEnabled[idx] = isOn;
                seasonManagerNow.flowerEnabled[idx] = isOn;
                seasonManagerNow.Refresh();
                DebugLayout();
                
                if (isOn)
                    Debug.Log($"Фільтр: {flowers[idx].flowerName} {(isOn ? "включено" : "виключено")}");
                RebuildCalendar();
            });
        }
    }

    // ─────────────────────────────────────────────
    //  Збереження
    // ─────────────────────────────────────────────

    private void PersistEvents()
    {
        PlayerPrefs.SetString(EVENTS_KEY, JsonUtility.ToJson(eventList));
        PlayerPrefs.Save();
    }

    private void LoadEvents()
    {
        string raw = PlayerPrefs.GetString(EVENTS_KEY, "");
        if (!string.IsNullOrEmpty(raw))
            eventList = JsonUtility.FromJson<EventList>(raw) ?? new EventList();
    }
}