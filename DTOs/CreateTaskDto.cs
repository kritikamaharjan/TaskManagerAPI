namespace TaskManagerAPI.DTOs
{
    public class CreateTaskDto
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; }
    }
}