namespace Blazor_02.Models
{
    public class ToDoItem
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        private bool _isCompleted;
        public bool IsCompleted
        {
            get => this._isCompleted;
            set
            {
                this._isCompleted = value;
                if (value)
                {
                    this.DateCompleted = DateTime.Now;
                }
            }
        }
        public DateTime DateCompleted { get; set; }
    }
}
