
namespace GameView.Models
{
    public class Devices : BaseEntity
    {
        public ICollection<Game>? games { get; set; }
        [MaxLength(50)]
        public string icon { get; set; }
    }
}
