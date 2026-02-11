using Microsoft.Maui.Controls;
using Kalkulator_BMI.Models;

namespace Kalkulator_BMI.Views
{
    [QueryProperty(nameof(BmiString), "bmi")]
    public partial class ResultsPage : ContentPage
    {
        public string BmiString { get; set; }

        BmiResult? result;

        public ResultsPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (!string.IsNullOrEmpty(BmiString) && double.TryParse(BmiString, out var v))
            {
                result = BmiResult.FromValue(v);
                BmiLabel.Text = v.ToString("F2");
                InfoLabel.Text = result.Category;
                InfoLabel.TextColor = result.DisplayColor;
            }
        }
    }
}
