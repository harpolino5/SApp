using System.Xml;

namespace SApp;

public partial class MainPage : ContentPage
{
    private const int COLUMN_WIDTH = 110;
    private const int CELL_PADDING = 4;

    private ScheduleSearcher _searcher = new ScheduleSearcher();
    private AttributeValuesReader _valuesReader = new AttributeValuesReader();
    private HtmlConverter _htmlConverter = new HtmlConverter();
    private string _xmlFilePath = "";
    private string[] _attributeTitles = { "Усі поля", "День", "Предмет", "Викладач", "Аудиторія", "Група" };
    private string[] _attributeNames =
    {
        SearchCriteria.ALL_FIELDS, "day", "subject", "teacher", "room", "group"
    };

    public MainPage()
    {
        InitializeComponent();
        strategyPicker.Items.Add("DOM");
        strategyPicker.Items.Add("SAX");
        strategyPicker.Items.Add("LINQ to XML");
        strategyPicker.SelectedIndex = 0;

        for (int index = 0; index < _attributeTitles.Length; index++)
        {
            attributePicker.Items.Add(_attributeTitles[index]);
        }
        attributePicker.SelectedIndex = 0;
    }

    private async void OnOpenClicked(object sender, EventArgs e)
    {
        FileResult? pickedFile = await FilePicker.Default.PickAsync();
        if (pickedFile == null)
        {
            return;
        }

        _xmlFilePath = pickedFile.FullPath;
        ClearTable();
        statusLabel.Text = "Файл: " + Path.GetFileName(_xmlFilePath);
        await FillValuesPicker();
    }

    private async void OnAttributeChanged(object sender, EventArgs e)
    {
        await FillValuesPicker();
    }

    private async Task FillValuesPicker()
    {
        valuesPicker.ItemsSource = null;
        if (_xmlFilePath == "" || attributePicker.SelectedIndex < 0)
        {
            return;
        }

        try
        {
            string attributeName = _attributeNames[attributePicker.SelectedIndex];
            valuesPicker.ItemsSource = _valuesReader.GetValues(_xmlFilePath, attributeName);
        }
        catch (XmlException)
        {
            await DisplayAlert("Помилка", "Файл має неправильний формат XML.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Помилка", exception.Message, "OK");
        }
    }

    private void OnValueChosen(object sender, EventArgs e)
    {
        if (valuesPicker.SelectedItem != null)
        {
            searchEntry.Text = valuesPicker.SelectedItem.ToString();
        }
    }

    private async void OnSearchClicked(object sender, EventArgs e)
    {
        if (_xmlFilePath == "")
        {
            await DisplayAlert("Увага", "Спочатку відкрийте XML-файл.", "OK");
            return;
        }

        if (attributePicker.SelectedIndex < 0)
        {
            attributePicker.SelectedIndex = 0;
        }

        SearchCriteria criteria = new SearchCriteria();
        criteria.AttributeName = _attributeNames[attributePicker.SelectedIndex];
        criteria.Keyword = (searchEntry.Text ?? "").Trim();

        _searcher.SetMethod((SearchMethod)strategyPicker.SelectedIndex);

        try
        {
            List<LessonRecord> foundRecords = _searcher.Search(_xmlFilePath, criteria);
            DrawTable(foundRecords);
            statusLabel.Text = "Файл: " + Path.GetFileName(_xmlFilePath)
                + " | Спосіб: " + strategyPicker.SelectedItem
                + " | Знайдено: " + foundRecords.Count;
        }
        catch (XmlException)
        {
            await DisplayAlert("Помилка", "Файл має неправильний формат XML.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Помилка", exception.Message, "OK");
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        searchEntry.Text = "";
        attributePicker.SelectedIndex = 0;
        valuesPicker.ItemsSource = null;
        ClearTable();
        statusLabel.Text = "Результати очищено";
    }

    private async void OnConvertClicked(object sender, EventArgs e)
    {
        if (_xmlFilePath == "")
        {
            await DisplayAlert("Увага", "Спочатку відкрийте XML-файл.", "OK");
            return;
        }

        await DisplayAlert("XSL", "Далі виберіть файл schedule.xsl.", "OK");
        FileResult? xslFile = await FilePicker.Default.PickAsync();
        if (xslFile == null)
        {
            return;
        }

        try
        {
            string htmlFilePath = _htmlConverter.Convert(_xmlFilePath, xslFile.FullPath);
            await DisplayAlert("Готово", "HTML збережено:\n" + htmlFilePath, "OK");
            await Launcher.Default.OpenAsync(new OpenFileRequest("Розклад", new ReadOnlyFile(htmlFilePath)));
        }
        catch (Exception exception)
        {
            await DisplayAlert("Помилка", exception.Message, "OK");
        }
    }

    private void ClearTable()
    {
        tableGrid.Children.Clear();
        tableGrid.RowDefinitions.Clear();
        tableGrid.ColumnDefinitions.Clear();
    }

    private void DrawTable(List<LessonRecord> records)
    {
        ClearTable();

        string[] headers = { "День", "Час", "Предмет", "Тип", "Викладач", "Аудиторія", "Група", "Тиждень", "Примітка" };

        for (int column = 0; column < headers.Length; column++)
        {
            tableGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(COLUMN_WIDTH)));
        }

        tableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int column = 0; column < headers.Length; column++)
        {
            AddCell(headers[column], column, 0, Colors.LightGray, true);
        }

        for (int row = 0; row < records.Count; row++)
        {
            LessonRecord record = records[row];
            tableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            string[] cellTexts =
            {
                record.Day, record.Time, record.Subject, record.Type, record.Teacher,
                record.Room, record.Group, record.Week, record.Note
            };
            for (int column = 0; column < cellTexts.Length; column++)
            {
                AddCell(cellTexts[column], column, row + 1, Colors.White, false);
            }
        }
    }

    private void AddCell(string text, int column, int row, Color backgroundColor, bool isBold)
    {
        Label cellLabel = new Label();
        cellLabel.Text = text;
        cellLabel.Padding = CELL_PADDING;
        cellLabel.TextColor = Colors.Black;
        cellLabel.BackgroundColor = backgroundColor;
        if (isBold)
        {
            cellLabel.FontAttributes = FontAttributes.Bold;
        }
        tableGrid.Add(cellLabel, column, row);
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Про програму",
            "Розклад у форматі XML\nЛабораторна робота №2\nАвтор: Юлія Акімова", "OK");
    }

    private async void OnExitClicked(object sender, EventArgs e)
    {
        bool confirmed = await DisplayAlert("Вихід", "Вийти з програми?", "Так", "Ні");
        if (confirmed)
        {
            Application.Current?.Quit();
        }
    }
}