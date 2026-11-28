namespace TicTacToe
{
	/// <summary>
	/// CUSTOM CLASS: Board
	/// Represents the Tic-Tac-Toe grid. The Board's only job is to store the
	/// markers and answer questions about them (is a space empty? did someone
	/// win? is the full?). It does NOT read input or print anything,
	/// which keeps it focused on one responsibility (the "S" in SOLID).
	/// </summary>
	public class Board
	{
		// The character used to show an empty space on the grid.
		public const char EmptySpace = '-';
		
		// COLLECTION: a 2D array that stores the marker in every grid space.
		// grid[row, col] holds 'X', 'O', or '-' for an empty space.
		private readonly char[,] grid;

		// How many rows/columns the board has (3 for a standard game).
		public int Size { get; }

		/// <summary>
		/// Creates a new board of the given size and fills it with empty spaces.
		/// </summary>
		public Board(int size = 3)
		{
			Size = size;
			grid = new char[size, size];
			Reset();
		}
		
		/// <summary>
		/// Fills every space with the empty marker. Called when the board is
		/// created and again before each rematch (InitializeBoard in my pseudocode).
		/// </summary>
		public void Reset()
		{
			for(int row = 0; row < Size; row++)
			{
				for(int col = 0; col < Size; col++)
				{
					grid[row, col] = EmptySpace;
				}
			}
		}

		/// <summary>
		/// Returns the marker store at a space so other classes can read the
		/// board without being able to change it directly.
		/// </summary>
		public char GetSpace(int row, int col)
		{
			return grid[row, col];
		}
		
		/// <summary>
		/// Returns true if the space has no marker in it yet.
		/// </summary>
		public bool IsSpaceEmpty(int row, int col)
		{
			return grid[row, col] == EmptySpace;
		}
		
		/// <summary>
		/// Tries to place a player's marker. Returns false (and changes nothing)
		/// if the space is already taken, so the game loop can ask again.
		/// </summary>
		public bool PlaceMarker(int row, int col, char symbol)
		{
			if (!IsSpaceEmpty(row, col))
			{
				return false;
			}
		
			grid[row, col] = symbol;
			return true;
		}

		/// <summary>
		/// Checks every row, every column, and both diagonals to see if the
		/// given symbol fills a complete line. Uses loops so it still works
		/// if the board size is changed.
		/// </summary>
		public bool HasWinner(char symbol)
		{
			//Check each row and each column.
			for (int i = 0; i < Size; i++)
			{
				if (IsLineComplete(symbol, i, 0, 0, 1) || //row i, moving right
				    IsLineComplete(symbol, 0, i, 1, 0))   //column i, moving down
				{
					return true;
				}
			}
			
			// Check the two diagonals.
			return IsLineComplete(symbol, 0, 0, 1, 1) ||       // top-left to bottom-right
			       IsLineComplete(symbol, 0, Size - 1, 1, -1); // top-right to bottom-left
		}
		
		/// <summary>
		/// Helper used by HasWinner. Starts at (startRow, startCol) and steps
		/// across the board by (rowStep, colStep). Returns true only if every
		/// space on that line holds the symbol. Putting this repeated logic in
		/// one method means the row, column, and diagonal checks share code.
		/// </summary>
		private bool IsLineComplete(char symbol, int startRow, int startCol, int rowStep, int colStep)
		{
			for (int i = 0; i < Size; i++)
			{
				if (grid[startRow + i * rowStep, startCol + i * colStep] != symbol)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Returns true when no empty spaces are left. If nobody has won and
		/// the board is full, the game is a draw.
		/// </summary>
		public bool IsFull()
		{
			foreach (char space in grid)
			{
				if (space == EmptySpace)
				{
					return false;
				}
			}
			return true;
		}
	}
}