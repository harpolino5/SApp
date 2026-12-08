using System.Xml;
using System.Xml.Linq;

namespace SApp;

public enum SearchMethod
{
    Dom,
    Sax,
    Linq
}

public interface ISearchStrategy
{
    List<LessonRecord> Search(string xmlFilePath, SearchCriteria criteria);
}

public class DomSearchStrategy : ISearchStrategy
{
    public List<LessonRecord> Search(string xmlFilePath, SearchCriteria criteria)
    {
        XmlDocument document = new XmlDocument();
        document.Load(xmlFilePath);

        List<LessonRecord> foundRecords = new List<LessonRecord>();
        XmlNodeList? lessonNodes = document.SelectNodes("//lesson");
        if (lessonNodes == null)
        {
            return foundRecords;
        }

        foreach (XmlNode lessonNode in lessonNodes)
        {
            XmlElement? element = lessonNode as XmlElement;
            if (element == null)
            {
                continue;
            }

            LessonRecord record = new LessonRecord();
            record.Day = element.GetAttribute("day");
            record.Time = element.GetAttribute("time");
            record.Subject = element.GetAttribute("subject");
            record.Type = element.GetAttribute("type");
            record.Teacher = element.GetAttribute("teacher");
            record.Room = element.GetAttribute("room");
            record.Group = element.GetAttribute("group");
            record.Week = element.GetAttribute("week");

            XmlNode? noteNode = element.SelectSingleNode("note");
            if (noteNode != null)
            {
                record.Note = noteNode.InnerText;
            }

            if (criteria.Matches(record))
            {
                foundRecords.Add(record);
            }
        }

        return foundRecords;
    }
}

public class SaxSearchStrategy : ISearchStrategy
{
    public List<LessonRecord> Search(string xmlFilePath, SearchCriteria criteria)
    {
        List<LessonRecord> allRecords = new List<LessonRecord>();
        LessonRecord? currentRecord = null;
        bool insideNote = false;

        using (XmlReader reader = XmlReader.Create(xmlFilePath))
        {
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "lesson")
                {
                    currentRecord = new LessonRecord();
                    currentRecord.Day = reader.GetAttribute("day") ?? "";
                    currentRecord.Time = reader.GetAttribute("time") ?? "";
                    currentRecord.Subject = reader.GetAttribute("subject") ?? "";
                    currentRecord.Type = reader.GetAttribute("type") ?? "";
                    currentRecord.Teacher = reader.GetAttribute("teacher") ?? "";
                    currentRecord.Room = reader.GetAttribute("room") ?? "";
                    currentRecord.Group = reader.GetAttribute("group") ?? "";
                    currentRecord.Week = reader.GetAttribute("week") ?? "";
                    allRecords.Add(currentRecord);
                }
                else if (reader.NodeType == XmlNodeType.Element && reader.Name == "note")
                {
                    insideNote = reader.IsEmptyElement == false;
                }
                else if (reader.NodeType == XmlNodeType.Text && insideNote && currentRecord != null)
                {
                    currentRecord.Note = reader.Value;
                }
                else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "note")
                {
                    insideNote = false;
                }
            }
        }

        List<LessonRecord> foundRecords = new List<LessonRecord>();
        foreach (LessonRecord record in allRecords)
        {
            if (criteria.Matches(record))
            {
                foundRecords.Add(record);
            }
        }

        return foundRecords;
    }
}

public class LinqSearchStrategy : ISearchStrategy
{
    public List<LessonRecord> Search(string xmlFilePath, SearchCriteria criteria)
    {
        XDocument document = XDocument.Load(xmlFilePath);

        return document.Descendants("lesson")
            .Select(element => new LessonRecord
            {
                Day = (string?)element.Attribute("day") ?? "",
                Time = (string?)element.Attribute("time") ?? "",
                Subject = (string?)element.Attribute("subject") ?? "",
                Type = (string?)element.Attribute("type") ?? "",
                Teacher = (string?)element.Attribute("teacher") ?? "",
                Room = (string?)element.Attribute("room") ?? "",
                Group = (string?)element.Attribute("group") ?? "",
                Week = (string?)element.Attribute("week") ?? "",
                Note = (string?)element.Element("note") ?? ""
            })
            .Where(record => criteria.Matches(record))
            .ToList();
    }
}

public class ScheduleSearcher
{
    private ISearchStrategy _currentStrategy = new DomSearchStrategy();

    public void SetMethod(SearchMethod method)
    {
        if (method == SearchMethod.Sax)
        {
            _currentStrategy = new SaxSearchStrategy();
        }
        else if (method == SearchMethod.Linq)
        {
            _currentStrategy = new LinqSearchStrategy();
        }
        else
        {
            _currentStrategy = new DomSearchStrategy();
        }
    }

    public List<LessonRecord> Search(string xmlFilePath, SearchCriteria criteria)
    {
        return _currentStrategy.Search(xmlFilePath, criteria);
    }
}