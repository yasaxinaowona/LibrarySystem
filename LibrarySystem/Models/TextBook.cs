using LibrarySystem.Models;

namespace LibrarySystem.Models;

public class TextBook : LibraryItem
{
    public string Publisher { get; }

    public TextBook(int id, string title, string publisher)
        : base(id, title, ItemType.TextBook)
    {
        Publisher = publisher;
    }

    public override string GetDetails() => $"TextBook: {Title}, Publisher: {Publisher}";
}