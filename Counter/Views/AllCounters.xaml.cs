namespace Counter.Views;

public partial class AllCounters : ContentPage
{
    public AllCounters()
    {
        InitializeComponent();

        BindingContext = new Models.AllCounters();
    }

    protected override void OnAppearing()
    {
        ((Models.AllCounters)BindingContext).LoadCounters();
    }

    private async void countersCollectionSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count != 0)
        {
            var counter = (Models.Counter)e.CurrentSelection[0];
            await Shell.Current.GoToAsync($"{nameof(CounterPage)}?{nameof(CounterPage.ItemId)}={counter.Filename}");
            countersCollection.SelectedItem = null;
        }
    }

    private async void AddClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("New Counter", "Enter conter name:");
        if (!string.IsNullOrWhiteSpace(name))
        {
            string val = await DisplayPromptAsync("Inital Value", "Enter strating value:", initialValue: "0");
            if (int.TryParse(val, out int num))
            {
                string fname = Path.Combine(FileSystem.AppDataDirectory, $"{Path.GetRandomFileName()}.counter.txt");
                File.WriteAllText(fname, $"{name}\n{num}");
                ((Models.AllCounters)BindingContext).LoadCounters();
            }
        }
    }
}