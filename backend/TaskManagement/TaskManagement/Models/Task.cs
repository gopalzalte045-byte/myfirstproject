namespace TaskManagement.Models
{
    public class Task
    {
        public int Id { get; set; }          // Primary Key
        public string Title { get; set; }    // Task title
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
