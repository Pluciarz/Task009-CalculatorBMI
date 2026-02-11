using Microsoft.Maui.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Kalkulator_BMI.ViewModels
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        string weightText = string.Empty;
        string heightText = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Weight
        {
            get => weightText;
            set
            {
                if (weightText == value)
                    return;
                weightText = value ?? string.Empty;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
            }
        }

        public string Height
        {
            get => heightText;
            set
            {
                if (heightText == value)
                    return;
                heightText = value ?? string.Empty;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
            }
        }

        bool TryGetValues(out double w, out double h)
        {
            w = 0; h = 0;
            return double.TryParse(weightText, out w) && double.TryParse(heightText, out h);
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

        public ICommand CalculateCommand { get; }

        public CalculatorViewModel()
        {
            CalculateCommand = new Command(OnCalculate, () => IsFormValid);
        }

        private async void OnCalculate()
        {
            if (!TryGetValues(out var weight, out var heightCm))
                return;

            var heightMeters = heightCm / 100.0;
            var bmi = weight / (heightMeters * heightMeters);

            await Shell.Current.GoToAsync($"result?bmi={bmi:F2}");
        }

        void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            (CalculateCommand as Command)?.ChangeCanExecute();
        }
    }
}
