namespace TicTacToe
{
	/// <summary>
	/// Represents one player. Stores the player's name and the marker
	/// (X or 0) they place on the board.
	/// </summary>
	public class Player
	{
		// The name shown in prompts, e.g. "Player X".
		public string Name { get; }
		
		// The marker this player places on the board.
		public char Symbol { get; }

		        public Player(string name, char symbol)
        {
            Name = name;
            Symbol = symbol;
        }

        /// <summary>
        /// Overrides the ToString method that every C# class inherits from object
        /// (polymorphism), so a Player displays as "Player X (X)".
        /// </summary>
        public override string ToString()
        {
            return $"{Name} ({Symbol})";
        }
    }
}
