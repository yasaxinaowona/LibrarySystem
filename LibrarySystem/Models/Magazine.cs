using LibrarySystem.Models;

namespace LibrarySystem.Models;

public class Magazine : LibraryItem
{
    public int IssueNumber { get; }

    public Magazine(int id, string title, int issue)
        : base(id, title, ItemType.Magazine)
    {
        IssueNumber = issue;
    }

    public override string GetDetails() => $"Magazine: {Title}, Issue #{IssueNumber}";
}