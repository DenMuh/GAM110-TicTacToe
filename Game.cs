namespace TicTacToe
{
    /// <summary>
    /// Runs the primary game loop and applies the rules of Tic-Tac-Toe.
    /// Game does not draw the screen, read keys, or store the grid itself;
    /// it hands those jobs to ConsoleRenderer, InputHandler, and Board.
    /// Those objects are passed in through the constructor, so any of them
    /// could be swapped out (for example, a computer player's input) without
    /// rewriting this class.
    /// </summary>
    public class Game
    {
        // ---- Objects the game depends on (given to us in the constructor) ----
        private readonly Board board;               // stores the grid and checks win/draw
        private readonly Scoreboard scoreboard;     // tracks wins and draws across games
        private readonly InputHandler input;        // reads and validates player input
        private readonly ConsoleRenderer renderer;  // draws the game on screen

        // COLLECTION: the List of players in turn order (X first, then O).
        // Turns move through this list, so adding a third player would only
        // mean adding another Player to the list.
        private readonly List<Player> players;

        // ---- Game state variables ----
        // Index into the players list for whoever's turn it is (0 = first player).
        private int currentPlayerIndex;

        // Controls the main loop. Set to false when the players choose to quit.
        private bool isPlaying;

        // Convenience property: the Player object whose turn it is.
        private Player CurrentPlayer => players[currentPlayerIndex];

        /// <summary>
        /// Stores all the objects the game needs and sets the starting state.
        /// Everything is initialized here, before the main loop begins.
        /// </summary>
        public Game(Board board, List<Player> players, Scoreboard scoreboard,
                    InputHandler input, ConsoleRenderer renderer)
        {
            this.board = board;
            this.players = players;
            this.scoreboard = scoreboard;
            this.input = input;
            this.renderer = renderer;

            currentPlayerIndex = 0;   // first player in the list (X) goes first
            isPlaying = true;         // the loop should start running
        }

                /// <summary>
        /// THE PRIMARY GAME LOOP.
        /// Each cycle: draw the screen, get a valid move, update the board,
        /// then check for a win or draw. If the game is over, update the
        /// scoreboard and ask about a rematch; otherwise switch players.
        /// The loop ends when isPlaying becomes false.
        /// </summary>
        public void Run()
        {
            while (isPlaying)
            {
                // 1. RENDER: show board, score, and whose turn it is.
                renderer.DrawGameScreen(board, scoreboard, players, CurrentPlayer);

                // 2. INPUT: ask for a row and column. The player types 1-3, but
                //    arrays start at 0, so subtract 1 to get the array index.
                int row = input.GetNumberInRange($"{CurrentPlayer.Name}, choose a row (1-{board.Size}): ", 1, board.Size) - 1;
                int col = input.GetNumberInRange($"{CurrentPlayer.Name}, choose a column (1-{board.Size}): ", 1, board.Size) - 1;

                // 3. UPDATE STATE: try to place the marker. If the space is taken,
                //    nothing changes and the same player gets another try.
                if (!board.PlaceMarker(row, col, CurrentPlayer.Symbol))
                {
                    renderer.Pause("That space is already taken. Please choose an empty space.");
                    continue;
                }

                // 4. CHECK RESULT: win first, then draw, otherwise next turn.
                if (board.HasWinner(CurrentPlayer.Symbol))
                {
                    scoreboard.RecordWin(CurrentPlayer.Symbol);
                    EndRound($"{CurrentPlayer.Name} wins!");
                }
                else if (board.IsFull())
                {
                    scoreboard.RecordDraw();
                    EndRound("The game ended in a draw.");
                }
                else
                {
                    SwitchPlayer();
                }
            }

            renderer.ShowMessage("Thanks for playing!");
        }

        /// <summary>
        /// Moves the turn to the next player in the list. The % (remainder)
        /// wraps back to the first player after the last one.
        /// </summary>
        private void SwitchPlayer()
        {
            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
        }

        /// <summary>
        /// Shows the final board and updated score, then asks whether to play
        /// again. A rematch resets the board but keeps the scoreboard.
        /// Choosing not to play sets isPlaying to false, which ends the loop.
        /// </summary>
        private void EndRound(string resultMessage)
        {
            renderer.DrawGameScreen(board, scoreboard, players, null);
            renderer.ShowMessage(resultMessage);

            if (input.GetYesNo("Play again? (Y/N): "))
            {
                board.Reset();
                currentPlayerIndex = 0;
            }
            else
            {
                isPlaying = false;
            }
        }

    }
}