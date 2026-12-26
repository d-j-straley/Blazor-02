namespace Blazor_02.Models
{
    public static class ToDoItemsRepository
    {
        private static readonly List<ToDoItem> toDoItems = new ()
        {
            new ToDoItem { ID = 1, Name = "Item 1", IsCompleted = false },
            new ToDoItem { ID = 2, Name = "Item 2", IsCompleted = true },
            new ToDoItem { ID = 3, Name = "Item 3", IsCompleted = false },
            new ToDoItem { ID = 4, Name = "Item 4", IsCompleted = true }
        };

        public static List<ToDoItem> GetToDoItems() => toDoItems.OrderBy(item => item.IsCompleted)
            .ThenByDescending(item => item.ID)
            .ToList();

        public static ToDoItem? GetToDoItemById(int id)
        {
            return toDoItems.FirstOrDefault(item => item.ID == id);
        }

        public static void AddToDoItem(ToDoItem toDoItem)
        {
            toDoItem.ID = toDoItems.Count == 0 ? 1 : toDoItems.Max(item => item.ID) + 1;
            toDoItems.Add(toDoItem);
        }

        public static void UpdateToDoItem(int id, ToDoItem toDoItem)
        {
            if (id != toDoItem.ID)
            {
                return;
            }

            var existingToDoItem = GetToDoItemById(id);
            if (existingToDoItem is not null)
            {
                existingToDoItem.Name = toDoItem.Name;
                existingToDoItem.IsCompleted = toDoItem.IsCompleted;
                existingToDoItem.DateCompleted = toDoItem.DateCompleted;
            }
        }

        public static void DeleteToDoItem(int id)
        {
            var toDoItem = GetToDoItemById(id);
            if (toDoItem is not null)
            {
                toDoItems.Remove(toDoItem);
            }
        }

        public static List<ToDoItem> SearchItems(string itemFilter)
        {
            return toDoItems
                .Where(item => item.Name.Contains(itemFilter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
