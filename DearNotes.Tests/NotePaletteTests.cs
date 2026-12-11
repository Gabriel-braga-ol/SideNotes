using DearNotes.Models;

namespace DearNotes.Tests
{
    public sealed class NotePaletteTests
    {
        [Fact]
        public void Colors_AreDistinct()
        {
            Assert.Equal(
                NotePalette.Colors.Count,
                NotePalette.Colors.Distinct().Count());
        }

        [Fact]
        public void DefaultColor_IsNewNoteColor()
        {
            var note = new Note();

            Assert.Equal(NotePalette.DefaultColor, note.Color);
            Assert.Contains(note.Color, NotePalette.Colors);
        }

        [Fact]
        public void Contains_IgnoresCaseAndRejectsOtherColors()
        {
            Assert.True(NotePalette.Contains(NotePalette.Colors[0].ToLowerInvariant()));
            Assert.False(NotePalette.Contains("#000000"));
        }

        [Fact]
        public void ColorAt_WhenIndexExceedsPalette_WrapsAround()
        {
            int count = NotePalette.Colors.Count;

            Assert.Equal(NotePalette.Colors[1], NotePalette.ColorAt(count + 1));
        }
    }
}
