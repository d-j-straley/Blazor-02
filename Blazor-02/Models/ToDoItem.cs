namespace Blazor_02.Models
{
    public class ToDoItem
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime DateCompleted { get; set; }
    }
}
