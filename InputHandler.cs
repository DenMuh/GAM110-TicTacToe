namespace TicTacToe
{
	/// <summary>
	/// Handles all reading and validating of what the player types.
	/// Keeping input in its own class means the game loop never has to
	/// worry about bad input; it only ever receieves values that are valid.
	/// </summary>
	public class InputHandler
	{
		/// <summary>
		/// Asks for a whole number between min and max (for example, a row from 1 to 3).
		/// Keeps asking until the player gives a valid answer.
		///
		/// How input is processed:
		/// 1. Read the raw text the player typed.
		/// 2. Trim spaces so " 2 " still counts as 2.
		/// 3. Use int.TryParse to check it is a number. TryParse returns false
		/// 	instead of crashing when the text is something like "abc".
		/// 4. Check the number is inside the allowed range.
		/// 5. If either check fails, show a friendly error and ask again.
		/// </summary>
	public int GetNumberInRange(string prompt, int min, int max)
	{
		while (true)
		{
			Console.Write(prompt);
			string input = (Console.ReadLine() ?? "").Trim();

			// Step 3: is it a number at all?
			if (!int.TryParse(input, out int number))
			{
				Console.WriteLine($" \"{input}\" isn't a number. Please type a number from {min} to {max}.");
				continue;
			}

			// Step 4: is it on the board?
			if (number < min || number > max)
			{
				Console.WriteLine($" {number} is off the board. Please choose a number from {min} to {max}.");
				continue;
							
			}
			
			return number;
		}
	}

	/// <summary>
	/// Asks a yes/no question (used for "Play again?").
	/// Accepts Y, YES, N, or NO in any capitalization; anything else
	/// shows an error and asks again.
	/// </summary>
		public bool GetYesNo(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				string input = (Console.ReadLine() ?? "").Trim().ToUpper();

				if (input == "Y" || input == "YES")
				{
					return true;
				}
				if (input == "N" || input == "NO")
				{
					return false;
				}
			
				Console.WriteLine(" Please type Y for yes or N for no.");
			}
		}
	}
}