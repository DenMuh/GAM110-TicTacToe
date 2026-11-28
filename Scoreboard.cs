namespace TicTacToe
{
	/// <summary>
	/// Keeps track of wins and draws across multiple games, so the score
	/// carries over when the players choose a rematch.
	/// </summary>
	public class Scoreboard
	{
		// COLLECTION: a Dictionary that maps each player's symbol to their win count.
		// Example: { 'X' : 2, '0' : 1 }. Looking up by symbol makes it easy
		// to add a point to whoever just won.
		private readonly Dictionary<char, int> wins = new Dictionary<char, int>();

		// Number of games that ended with a full board and no winner.
		public int Draws { get; private set; }

		/// <summary>
		/// Creates a scoreboard with every player starting at 0 wins.
		/// </summary>
		public Scoreboard(List<Player> players)
		{
			foreach (Player player in players)
			{
				wins[player.Symbol] = 0;
			}
			Draws = 0;
		}
		
		/// <summary>
		/// Adds one win for the player with the given symbol.
		/// </summary>
		public void RecordWin(char symbol)
		{
			wins[symbol]++;
		}

		/// <summary>
		/// Adds one to the draw count.
		/// </summary>
		public void RecordDraw()
		{
			Draws++;
		}

		/// <summary>
		/// Returns how many games the player with this symbol has won.
		/// </summary>
		public int GetWins(char symbol)
		{
			return wins[symbol];
		}
	}
}