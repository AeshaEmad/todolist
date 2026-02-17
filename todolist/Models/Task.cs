namespace todolist.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public string FileName { get; set; }
        public string UserName { get; set; }
    }
}
