namespace Counter.Views;

[QueryProperty(nameof(ItemId), nameof(ItemId))]

public partial class CounterPage : ContentPage
{
    public string ItemId
    {
        set => LoadCounter(value);
    }

    public CounterPage()
    {
        InitializeComponent();

        string appDataPath = FileSystem.AppDataDirectory;
        string randomFileName = $"{Path.GetRandomFileName()}.counter.txt";
        LoadCounter(Path.Combine(appDataPath, randomFileName));
    }

    private void AddButtonClicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Counter counter)
        {
            counter.Value++;
            ValueLabel.Text = $"{counter.Value}";
            File.WriteAllText(counter.Filename, $"{counter.Name}\n{counter.Value}");
        }
    }

    private void SubButtonClicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Counter counter)
        {
            counter.Value--;
            ValueLabel.Text = $"{counter.Value}";
            File.WriteAllText(counter.Filename, $"{counter.Name}\n{counter.Value}");
        }
    }

    private void LoadCounter(string fileName)
    {
        Models.Counter counter = new Models.Counter();
        counter.Filename = fileName;
        if (File.Exists(fileName))
        {
            counter.Date = File.GetCreationTime(fileName);
            var lines = File.ReadAllLines(fileName);
            counter.Name = lines[0];
            counter.Value = int.Parse(lines[1]);
        }
        else
        {
            counter.Name = "New Counter";
            counter.Value = 0;
        }
        BindingContext = counter;
    }
}