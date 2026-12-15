using Xunit;
using Todo.Core;

namespace Todo.Core.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_IncreasesCount_AndTrimsTitle()
    {
        var list = new TodoList();
        list.Add("  task  ");

        Assert.Equal(1, list.Count);
        Assert.Equal("task", list.Items.First().Title);
    }

    [Fact]
    public void Remove_ById_Works()
    {
        var list = new TodoList();
        var item = list.Add("a");

        Assert.True(list.Remove(item.Id));
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Find_ReturnsMatchesCaseInsensitive()
    {
        var list = new TodoList();
        list.Add("Buy milk");
        list.Add("Read book");

        var found = list.Find("buy").ToList();

        Assert.Single(found);
        Assert.Equal("Buy milk", found[0].Title);
    }

    [Fact]
    public void SaveAndLoad_PreservesItemsAndState()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"todo_test_{Guid.NewGuid()}.json");

        try
        {
            var originalList = new TodoList();
            var first = originalList.Add("First task");
            var second = originalList.Add("Second task");
            second.MarkDone();

            originalList.Save(tempFile);

            var restoredList = new TodoList();
            restoredList.Load(tempFile);

            Assert.Equal(2, restoredList.Count);
            Assert.Equal(first.Id, restoredList.Items[0].Id);
            Assert.Equal("First task", restoredList.Items[0].Title);
            Assert.False(restoredList.Items[0].IsDone);

            Assert.Equal(second.Id, restoredList.Items[1].Id);
            Assert.Equal("Second task", restoredList.Items[1].Title);
            Assert.True(restoredList.Items[1].IsDone);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}