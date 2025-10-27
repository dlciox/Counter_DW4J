namespace Counter
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }


        private void OnCounterSub(object sender, EventArgs e)
        {
            count--;
            UpdateLabel();
        }

        private void OnCounterAdded(object sender, EventArgs e)
        {
            count++;
            UpdateLabel();
        }

        private void UpdateLabel()
        {
            CounterBtn.Text = count.ToString();
        }
    }

}
