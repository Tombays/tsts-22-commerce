using System;
using System.Globalization;
using System.Windows.Data;

namespace tsts_22_commerce.Converters
{
    /// <summary>
    /// Инвертирует bool — используется для связки RadioButton «Расход» с IsIncoming=false.
    /// </summary>
    [ValueConversion(typeof(bool), typeof(bool))]
    public class InverseBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : value;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : value;
    }
}
