namespace OutboxPattern.BackgrondService.API.Models
{
    public class OrderOutbox
    {
        public OrderOutbox()
        {
            Id = Guid.CreateVersion7();
        }

        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsFailed { get; set; }
        public DateTimeOffset CreateAt { get; set; }
        public string? FailMessage { get; set; }
        public DateTimeOffset? CompleteDate { get; set; }
        public int TryCount { get; set; }
    }
}
