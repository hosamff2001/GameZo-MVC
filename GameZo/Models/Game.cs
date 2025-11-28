namespace GameView.Models
{
    public class Game : BaseEntity
    {
        [MaxLength(2500)]
        public string description { get; set; }
        [MaxLength(500)]
        public string cover { get; set; }
        public int categoryId { get; set; }
        public Category? category { get; set; }
        public ICollection<Devices>? devices { get; set; }
    }
}
