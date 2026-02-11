using Microsoft.Maui.Controls;

namespace Kalkulator_BMI.Views
{
    public partial class SettingsPage : ContentPage
    {
        public SettingsPage()
        {
            InitializeComponent();
            ThemePicker.SelectedIndex = 0;
        }

        private void OnSaveClicked(object sender, System.EventArgs e)
        {
            var idx = ThemePicker.SelectedIndex;
            if (idx == 1)
                App.Current.UserAppTheme = AppTheme.Light;
            else if (idx == 2)
                App.Current.UserAppTheme = AppTheme.Dark;
            else
                App.Current.UserAppTheme = AppTheme.Unspecified;
        }
    }
}
