using System;
using System.Collections.Generic;
using System.Linq;

namespace DearNotes.Models
{
    /// <summary>
    /// Cores disponíveis para as notas, compartilhadas pela atribuição
    /// automática e pelo seletor de cor do editor.
    /// </summary>
    public static class NotePalette
    {
        public static IReadOnlyList<string> Colors { get; } =
        [
            "#B8E6D0",
            "#F7D794",
            "#D8C4F1",
            "#F3B3B3",
            "#A8D8EA"
        ];

        public static string DefaultColor => Colors[0];

        public static bool Contains(string color)
        {
            return Colors.Contains(color, StringComparer.OrdinalIgnoreCase);
        }

        public static string ColorAt(int index)
        {
            return Colors[index % Colors.Count];
        }
    }
}
