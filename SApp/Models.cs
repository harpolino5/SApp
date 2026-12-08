namespace SApp;

public class LessonRecord
{
    public string Day { get; set; } = "";
    public string Time { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Type { get; set; } = "";
    public string Teacher { get; set; } = "";
    public string Room { get; set; } = "";
    public string Group { get; set; } = "";
    public string Week { get; set; } = "";
    public string Note { get; set; } = "";

    public string GetValue(string attributeName)
    {
        if (attributeName == "day") return Day;
        if (attributeName == "subject") return Subject;
        if (attributeName == "teacher") return Teacher;
        if (attributeName == "room") return Room;
        if (attributeName == "group") return Group;
        return "";
    }
}

public class SearchCriteria
{
    public const string ALL_FIELDS = "all";

    public string AttributeName { get; set; } = ALL_FIELDS;
    public string Keyword { get; set; } = "";

    public bool Matches(LessonRecord record)
    {
        if (Keyword == "")
        {
            return true;
        }

        if (AttributeName == ALL_FIELDS)
        {
            return Contains(record.Day) || Contains(record.Time) || Contains(record.Subject)
                || Contains(record.Type) || Contains(record.Teacher) || Contains(record.Room)
                || Contains(record.Group) || Contains(record.Week) || Contains(record.Note);
        }

        return Contains(record.GetValue(AttributeName));
    }

    private bool Contains(string text)
    {
        return text.Contains(Keyword, StringComparison.OrdinalIgnoreCase);
    }
}