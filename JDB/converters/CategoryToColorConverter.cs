using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace JDB.converters
{
    public class CategoryToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var category = value as string;
            return category switch
            {
                "Classic" => Brushes.AntiqueWhite,
                "Pun" => Brushes.Aqua,
                "Dad-Joke" => Brushes.AliceBlue,
                "Riddle" => Brushes.Beige,
                "Wordplay" => Brushes.Goldenrod,
                _ => Brushes.Coral,
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
