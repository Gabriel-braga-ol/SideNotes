using System;
using System.Globalization;
using System.Windows.Data;

namespace DearNotes.Views.Converters
{
    /// <summary>
    /// Indica se a cor de uma amostra do seletor é a cor atual da nota.
    /// </summary>
    public sealed class ColorMatchConverter : IMultiValueConverter
    {
        public object Convert(
            object?[] values,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            return values.Length == 2 &&
                   values[0] is string swatchColor &&
                   values[1] is string noteColor &&
                   string.Equals(
                       swatchColor,
                       noteColor,
                       StringComparison.OrdinalIgnoreCase);
        }

        public object[] ConvertBack(
            object? value,
            Type[] targetTypes,
            object? parameter,
            CultureInfo culture)
        {
            throw new NotSupportedException(
                "A cor selecionada muda pelo comando do seletor.");
        }
    }
}
