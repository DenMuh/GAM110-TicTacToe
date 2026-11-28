namespace TicTacToe
{
    /// <summary>
    /// Entry point. Creates every object the game needs, connects them,
    /// and starts the game loop.
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            // ---- Initialize all variables, objects, and starting data ----
            // This all happens BEFORE the main loop begins.

            // The game grid: 3x3, every space starts empty ('-').
            Board board = new Board(3);

            // COLLECTION: the players in turn order. X always starts.
            List<Player> players = new List<Player>
            {
                new Player("Player X", 'X'),
                new Player("Player O", 'O')
            };

            // Scoreboard starts every player at 0 wins and 0 draws.
            Scoreboard scoreboard = new Scoreboard(players);

            // Helpers for reading input and drawing the screen.
            InputHandler input = new InputHandler();
            ConsoleRenderer renderer = new ConsoleRenderer();

            // Give the game everything it needs, then start the loop.
            Game game = new Game(board, players, scoreboard, input, renderer);
            game.Run();
        }
    }
}
