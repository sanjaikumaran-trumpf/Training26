// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Wordle Game
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------using static System.Console;
using System.Diagnostics;
using static System.Console;

#region Class Program -----------------------------------------------------------------------------
class Program {
   #region Constructor ----------------------------------------------
   public Program () {
      wordList = File.ReadAllLines ("./Data/word_list.txt");
      targetWord = GetWord ();
      // Console config
      OutputEncoding = System.Text.Encoding.UTF8;
      CursorVisible = false;
      Debug.WriteLine ($"Target Word: {targetWord}");
      PrintBoard ();
   }
   #endregion

   #region Methods --------------------------------------------------
   public static void Main () {
      new Program ().Run ();
   }

   /// <summary>Manages the Wordle game loop and handles keyboard input until the game ends</summary>
   public void Run () {
      while (true) {
         if (currentRow >= totalChances * rowSpacing) {
            PrintMsg ("You've run out of attempts! The correct word was: " + targetWord, ConsoleColor.Red);
            break;
         }
         var inputKey = ReadKey (true);
         PrintMsg (new string (' ', WindowWidth));
         switch (inputKey.Key) {
            case ConsoleKey.Backspace:
               HandleBackspace ();
               break;
            case ConsoleKey.Enter:
               if (guessedLetters.Count == wordSize && SubmitGuess ())
                  return;
               break;
            default:
               AddCharacter (inputKey.KeyChar);
               break;
         }
      }
   }
   #endregion

   #region Implementation -------------------------------------------
   // Submit and evaluate the guess when Enter is pressed
   bool SubmitGuess () {
      if (!IsWord (string.Join ("", guessedLetters))) {
         PrintMsg ("Invalid word. Please enter a valid word.", ConsoleColor.Magenta);
         return false;
      }
      currentCol = 0;
      char[] remaining = targetWord.ToCharArray ();
      ConsoleColor[] colors = new ConsoleColor[wordSize];
      for (int i = 0; i < wordSize; i++) {
         if (guessedLetters[i] == targetWord[i]) {
            colors[i] = ConsoleColor.Green;
            remaining[i] = '\0';
         }
      }
      for (int i = 0; i < wordSize; i++) {
         char ch = guessedLetters[i];
         if (colors[i] != ConsoleColor.Green) {
            int index = Array.IndexOf (remaining, ch);
            if (index != -1) {
               colors[i] = ConsoleColor.Yellow;
               remaining[index] = '\0';
            } else {
               colors[i] = ConsoleColor.DarkGray;
            }
         }
         ForegroundColor = colors[i];
         ReplaceChar (colSpacing * i, currentRow, ch);
         ReplaceChar ((ch - 'A') % 9 * 3 % 25, totalChances + (wordSize * (rowSpacing - 1)) + (ch > 'R' ? 3 : ch > 'I' ? 2 : 1), ch);
         ResetColor ();
      }
      if (colors.All (c => c is ConsoleColor.Green)) {
         PrintMsg ("Congratulations! You've guessed the word correctly!", ConsoleColor.Green);
         return true;
      }
      guessedLetters = [];
      ReplaceChar (0, currentRow += rowSpacing, '\u25cc'); // Set current cursor position
      return false;
   }

   // Handle backspace to remove the last entered character
   void HandleBackspace () {
      if (currentCol <= 0) return;
      guessedLetters.RemoveAt (guessedLetters.Count - 1);
      ReplaceChar (currentCol -= colSpacing, currentRow, '\u25cc');
      if (currentCol < (wordSize - 1) * colSpacing)
         ReplaceChar (currentCol + colSpacing, currentRow, '\u00b7');
   }

   // Add valid alphabetical characters to the current guess
   void AddCharacter (char inputChar) {
      inputChar = char.ToUpper (inputChar);
      if (inputChar is < 'A' or > 'Z' || currentCol >= wordSize * colSpacing)
         return;
      guessedLetters.Add (inputChar);
      SetCursorPosition (currentCol, currentRow);
      Write (inputChar);
      currentCol += colSpacing;
      if (currentCol < wordSize * colSpacing)
         ReplaceChar (currentCol, currentRow, '\u25cc');
   }

   // Selects and returns a random word from the available word list
   string GetWord () => wordList[Random.Shared.Next (wordList.Length)].Trim ();

   // Checks whether the given string exists in the available word list
   bool IsWord (string givenWord) => wordList.Contains (givenWord);

   // Draws the Wordle board with empty cell placeholders and displays the alphabet keyboard below it
   void PrintBoard () {
      for (int row = 0; row < totalChances; row++)
         for (int col = 0; col < wordSize; col++)
            ReplaceChar (col * colSpacing, row * rowSpacing, row == 0 && col == 0 ? '\u25cc' : '\u00b7');
      SetCursorPosition (0, totalChances * rowSpacing);
      char letter = 'A';
      for (int row = 0; row < 3; row++) {
         int rowSize = row == 2 ? 8 : 9;
         for (int col = 0; col < rowSize; col++) Write ($"{letter++}  ");
         WriteLine ();
      }
   }

   // Prints the specified message in the given color at the designated console row
   void PrintMsg (string msg, ConsoleColor clr = ConsoleColor.White) {
      SetCursorPosition (0, (6 * rowSpacing) + 4);
      ForegroundColor = clr;
      WriteLine (msg);
      ResetColor ();
   }

   // Writes a character at the specified console position and restores the original cursor position
   void ReplaceChar (int left, int top, char character) {
      int x = CursorLeft, y = CursorTop;
      SetCursorPosition (left, top);
      Write (character);
      SetCursorPosition (x, y);
   }
   #endregion

   #region Private Data ---------------------------------------------
   string[] wordList;
   string targetWord;
   int currentRow = 0, currentCol = 0, totalChances = 6, wordSize = 5, rowSpacing = 2, colSpacing = 6;
   List<char> guessedLetters = [];
   #endregion
}
#endregion