namespace Kalkulator_BMI.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        public class NumericOnlyBehavior : Behavior<Entry>
        {
            protected override void OnAttachedTo(Entry entry)
            {
                base.OnAttachedTo(entry);
                entry.TextChanged += OnTextChanged;
            }
            protected override void OnDetachingFrom(Entry entry)
            {
                base.OnDetachingFrom(entry);
                entry.TextChanged -= OnTextChanged;
            }
            private void OnTextChanged(object? sender, TextChangedEventArgs e)
            {
                if (sender is Entry entry && !string.IsNullOrEmpty(e.NewTextValue))
                {
                    if (!double.TryParse(e.NewTextValue, out _))
                        entry.Text = e.OldTextValue;
                }
            }
        }
    }
}
