namespace OutboxPattern.BackgrondService.API.Dtos
{
    public class OrderCreateDto
    {
        public string ProductName { get; set; } = default!;
        public string CustomerEmail { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
