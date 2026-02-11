using Microsoft.Maui.Graphics;

namespace Kalkulator_BMI.Models
{
    public class BmiResult
    {
        public double Value { get; }
        public string Category { get; }
        public Color DisplayColor { get; }

        BmiResult(double value, string category, Color color)
        {
            Value = value;
            Category = category;
            DisplayColor = color;
        }

        public static BmiResult FromValue(double value)
        {
            if (value >= 30)
                return new BmiResult(value, "Otyłość", Colors.Red);
            if (value >= 25)
                return new BmiResult(value, "Nadwaga", Colors.Orange);
            if (value >= 18.5)
                return new BmiResult(value, "Norma", Colors.Black);
            return new BmiResult(value, "Niedowaga", Colors.Orange);
        }
    }
}
