using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Kalkulator_BMI.ViewModels
{
    public partial class CalculatorViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        string weight = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        string height = string.Empty;

        bool TryGetValues(out double w, out double h)
        {
            w = 0; h = 0;
            return double.TryParse(weight, out w) && double.TryParse(height, out h);
        }

        public bool IsFormValid
        {
            get
            {
                if (!TryGetValues(out var w, out var h))
                    return false;
                return w > 0 && h > 0;
            }
        }

        public CalculatorViewModel()
        {
        }

        partial void OnWeightChanged(string value)
        {
            CalculateCommand.NotifyCanExecuteChanged();
        }

        partial void OnHeightChanged(string value)
        {
            CalculateCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanCalculate))]
        private async Task CalculateAsync()
        {
            if (!TryGetValues(out var weightVal, out var heightCm))
                return;

            var heightMeters = heightCm / 100.0;
            var bmi = weightVal / (heightMeters * heightMeters);

            await Shell.Current.GoToAsync($"result?bmi={bmi:F2}");
        }

        private bool CanCalculate() => IsFormValid;
    }
}
