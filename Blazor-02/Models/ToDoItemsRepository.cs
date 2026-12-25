namespace Blazor_02.Models
{
    public static class ToDoItemsRepository
    {
        private static readonly List<ToDoItem> toDoItems = new();

        public static List<ToDoItem> GetToDoItems() => toDoItems;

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
    }
}
