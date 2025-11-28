namespace GameView.Models
{
    public class GameDevice
    {
        public int deviceId { get; set; }
        public Devices? device { get; set; }
        public int gameId { get; set; }
        public Game? game { get; set; }
    }
}
