namespace WebMcp;

public sealed class TodoService
{
    public const int MaxTitleLength = 100;
    private readonly List<TodoItem> items = [];
    private int nextId = 1;

    public IReadOnlyList<TodoItem> Items => items;

    public event Action? Changed;

    public TodoItem Add(string? title)
    {
        title = title?.Trim();
        if (string.IsNullOrEmpty(title) || title.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Enter a title with 1 to {MaxTitleLength} characters.", nameof(title));
        }

        var item = new TodoItem(nextId++, title);
        items.Add(item);
        Changed?.Invoke();
        return item;
    }

    public TodoItem Complete(int id)
    {
        var index = items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            throw new ArgumentException($"Todo {id} was not found.", nameof(id));
        }

        var item = items[index];
        if (item.Completed)
        {
            return item;
        }

        var updated = item with { Completed = true };
        items[index] = updated;
        Changed?.Invoke();
        return updated;
    }

    public sealed record TodoItem(int Id, string Title, bool Completed = false);
}
