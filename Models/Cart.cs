namespace terrain.Models
{
    public class CartItem
    {
        public int TerrainId { get; set; }
        public string TerrainName { get; set; } = string.Empty;
        public DateTime ReservationDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
