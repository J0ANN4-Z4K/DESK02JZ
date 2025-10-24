namespace CounterJZ4F
{
    public partial class MainPage : ContentPage
    {
        int counterIndex = 0;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnAddCounterClicked(object sender, EventArgs e)
        {

            counterIndex++;

            var counterLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            var label = new Label
            {
                Text = $"Counter {counterIndex}: 0",
                FontSize = 24,
                VerticalOptions = LayoutOptions.Center
            };

            var AddToCounterButton = new Button
            {
                Text = "+",
                FontSize = 24
            };

            var RemoveFromCounterButton = new Button
            {
                Text = "-",
                FontSize = 24
            };

            int count = 0;

            AddToCounterButton.Clicked += (sender, args) =>
            {
                count++;
                label.Text = $"Counter {counterIndex}: {count}";
            };

            RemoveFromCounterButton.Clicked += (sender, args) =>
            {
                count--;
                label.Text = $"Counter {counterIndex}: {count}";
            };

            counterLayout.Children.Add(label);
            counterLayout.Children.Add(AddToCounterButton);
            counterLayout.Children.Add(RemoveFromCounterButton);

            CountersContainer.Children.Add(counterLayout);

            // CZĘŚĆ ZADANIA NA 2
            //private void AddClicked(object sender, EventArgs e)
            //{
            //    count++;
            //    CounterText.Text = $"Counter: {count}";
            //}
            //private void RemoveClicked(object sender, EventArgs e)
            //{
            //    count--;
            //    CounterText.Text = $"Counter: {count}";
            //}
        }
    }
}
