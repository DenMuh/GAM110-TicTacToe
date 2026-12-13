namespace TicTacToe
{
    /// <summary>
    /// Draws everything the player sees: the title, instructions, scoreboard,
    /// and the board itself. The Board class stores the data; this class only
    /// decides how that data looks on screen.
    /// </summary>
    public class ConsoleRenderer
    {
        /// <summary>
        /// Clears the screen and redraws the full game display. Called once at
        /// the start of every cycle of the game loop, so the player always sees
        /// the current board, the score, and whose turn it is.
        /// Pass null for currentPlayer to hide the turn line (used after a game ends).
        /// </summary>
        public void DrawGameScreen(Board board, Scoreboard scoreboard, List<Player> players, Player? currentPlayer)
        {
            ClearScreen();
            Console.WriteLine("=== TIC-TAC-TOE ===");
            Console.WriteLine("Get three of your markers in a row (across, down, or diagonal) to win.");
            Console.WriteLine($"On your turn, type a row number (1-{board.Size}), press Enter,");
            Console.WriteLine($"then type a column number (1-{board.Size}) and press Enter.");
            Console.WriteLine();

            DrawScoreboard(scoreboard, players);
            Console.WriteLine();
            DrawBoard(board);
            Console.WriteLine();

            // Only show whose turn it is while a game is in progress
            // (null is passed in when the game has just ended).
            // {currentPlayer} calls Player's overridden ToString() (polymorphism).
		if (currentPlayer != null)
            {
                Console.WriteLine($"Turn: {currentPlayer}");
            }
        }

        /// <summary>
        /// Prints the running score for every player plus the number of draws.
        /// </summary>
        public void DrawScoreboard(Scoreboard scoreboard, List<Player> players)
        {
            Console.Write("SCORE  ");
            foreach (Player player in players)
            {
                Console.Write($"{player.Name}: {scoreboard.GetWins(player.Symbol)}   ");
            }
            Console.WriteLine($"Draws: {scoreboard.Draws}");
        }

        /// <summary>
        /// Prints the grid with row and column numbers along the edges so the
        /// player can see which numbers to type.
        /// </summary>
        public void DrawBoard(Board board)
        {
            // Column numbers across the top.
            Console.Write("    ");
            for (int col = 0; col < board.Size; col++)
            {
                Console.Write($" {col + 1}  ");
            }
            Console.WriteLine();

            for (int row = 0; row < board.Size; row++)
            {
                // Row number on the left, then each space separated by |
                Console.Write($" {row + 1} ");
                for (int col = 0; col < board.Size; col++)
                {
                    Console.Write($" {board.GetSpace(row, col)} ");
                    if (col < board.Size - 1)
                    {
                        Console.Write("|");
                    }
                }
                Console.WriteLine();

                // Divider line between rows (not after the last row).
                if (row < board.Size - 1)
                {
                    Console.WriteLine("   " + string.Join("+", Enumerable.Repeat("---", board.Size)));
                }
            }
        }

        /// <summary>
        /// Prints a single message, such as an error or the result of a game.
        /// </summary>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// Shows a message and waits for Enter so the player has time to read
        /// it before the screen is cleared on the next loop cycle.
        /// </summary>
        public void Pause(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        /// <summary>
        /// Clears the console. Wrapped in try/catch because Console.Clear can
        /// throw an error in some environments (for example, when output is
        /// redirected), and the game should keep running if that happens.
        /// </summary>
        private void ClearScreen()
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                Console.WriteLine();
            }
        }
    }
}