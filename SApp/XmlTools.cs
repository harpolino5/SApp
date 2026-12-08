using System.Xml;
using System.Xml.Xsl;

namespace SApp;

public class AttributeValuesReader
{
    public List<string> GetValues(string xmlFilePath, string attributeName)
    {
        List<string> values = new List<string>();
        if (attributeName == SearchCriteria.ALL_FIELDS)
        {
            return values;
        }

        XmlDocument document = new XmlDocument();
        document.Load(xmlFilePath);

        XmlNodeList? lessonNodes = document.SelectNodes("//lesson");
        if (lessonNodes == null)
        {
            return values;
        }

        foreach (XmlNode lessonNode in lessonNodes)
        {
            XmlAttribute? attribute = lessonNode.Attributes?[attributeName];
            if (attribute != null && values.Contains(attribute.Value) == false)
            {
                values.Add(attribute.Value);
            }
        }

        values.Sort();
        return values;
    }
}

public class HtmlConverter
{
    private const string HTML_FILE_NAME = "schedule.html";

    public string Convert(string xmlFilePath, string xslFilePath)
    {
        string documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string htmlFilePath = Path.Combine(documentsFolder, HTML_FILE_NAME);

        XslCompiledTransform transform = new XslCompiledTransform();
        transform.Load(xslFilePath);
        transform.Transform(xmlFilePath, htmlFilePath);

        return htmlFilePath;
    }
}