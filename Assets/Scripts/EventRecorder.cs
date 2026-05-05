[System.Serializable]
public class EventRecord
{
    public int day;
    public int month;
    public int year;
    public string title;
    public string note;
    

    public EventRecord(int d, int m, int y, string t, string n)
    {
        day = d; month = m; year = y; title = t; note = n;
    }
}

[System.Serializable]
public class EventList
{
    public System.Collections.Generic.List<EventRecord> events
        = new System.Collections.Generic.List<EventRecord>();
}