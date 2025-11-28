namespace GameView.Models
{
    public class Category : BaseEntity
    {
        public ICollection<Game> games { get; set; }
    }
}