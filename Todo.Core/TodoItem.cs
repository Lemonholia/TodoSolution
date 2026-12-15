using System.Text.Json.Serialization;

namespace Todo.Core;

public class TodoItem
{
    [JsonInclude]
    public Guid Id { get; private set; } = Guid.NewGuid();

    [JsonInclude]
    public string Title { get; private set; } = string.Empty;

    [JsonInclude]
    public bool IsDone { get; private set; }

    [JsonConstructor]
    private TodoItem() { }

    public TodoItem(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title required", nameof(title));

        Title = title.Trim();
    }

    public void MarkDone() => IsDone = true;

    public void MarkUndone() => IsDone = false;

    public void Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Title required", nameof(newTitle));

        Title = newTitle.Trim();
    }
}