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
      availableWords = File.ReadAllLines ("./Data/word_list.txt");
      targetWord = GetWord ();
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

   public void Run () {
      while (true) {
         if (currentRow >= totalChances * rowSpacing) {
            PrintMessage ("You've run out of attempts! The correct word was: " + targetWord, ConsoleColor.Red);
            break;
         }
         var inputKey = ReadKey (true);
         PrintMessage (new string (' ', WindowWidth));
         // Remove character
         if (inputKey.Key is ConsoleKey.Backspace && currentColumn > 0) {
            guessedLetters.RemoveAt (guessedLetters.Count - 1);
            ReplaceChar (currentColumn -= columnSpacing, currentRow, '\u25cc'); // Update cursor position
            if (currentColumn < (wordSize - 1) * columnSpacing) ReplaceChar (currentColumn + columnSpacing, currentRow, '\u00b7'); // Set character placeholder
         }
         // Submit word
         if (inputKey.Key is ConsoleKey.Enter && guessedLetters.Count == wordSize) {
            if (!IsWord (string.Join ("", guessedLetters))) {
               PrintMessage ("Invalid word. Please enter a valid word.", ConsoleColor.Magenta);
               continue;
            }
            currentColumn = 0;
            char[] remaining = targetWord.ToCharArray ();
            ConsoleColor[] colors = new ConsoleColor[wordSize];
            for (int i = 0; i < wordSize; i++) {
               if (guessedLetters[i] == targetWord[i]) {
                  colors[i] = ConsoleColor.Green;
                  remaining[i] = '\0';
               }
            }
            for (int i = 0; i < wordSize; i++) {
               if (colors[i] != ConsoleColor.Green) {
                  int index = Array.IndexOf (remaining, guessedLetters[i]);
                  if (index != -1) {
                     colors[i] = ConsoleColor.Yellow;
                     remaining[index] = '\0';
                  } else {
                     colors[i] = ConsoleColor.DarkGray;
                  }
               }
               ForegroundColor = colors[i];
               ReplaceChar (columnSpacing * i, currentRow, guessedLetters[i]);
               ReplaceChar ((guessedLetters[i] - 'A') % 9 * 3 % 25, totalChances + (wordSize * (rowSpacing - 1)) + (guessedLetters[i] > 82 ? 3 : guessedLetters[i] > 73 ? 2 : 1), guessedLetters[i]);
               ResetColor ();
            }
            if (colors.All (c => c is ConsoleColor.Green)) {
               PrintMessage ("Congratulations! You've guessed the word correctly!", ConsoleColor.Green);
               break;
            }
            guessedLetters = [];
            ReplaceChar (0, currentRow += rowSpacing, '\u25cc'); // Set current cursor position
         }
         // Add character
         char inputChar = inputKey.KeyChar;
         if (inputChar is >= 'A' and <= 'Z' && currentColumn < wordSize * columnSpacing) {
            guessedLetters.Add (inputChar);
            SetCursorPosition (currentColumn, currentRow);
            Write (inputChar);
            if ((currentColumn += columnSpacing) < wordSize * columnSpacing) ReplaceChar (currentColumn, currentRow, '\u25cc');
         }
      }

   }
   #endregion

   #region Implementation -------------------------------------------
   // Selects and returns a random word from the available word list
   string GetWord () => availableWords[Random.Shared.Next (availableWords.Length)].Trim ();

   // Checks whether the given string exists in the available word list
   bool IsWord (string givenWord) => availableWords.Contains (givenWord);

   // Draws the Wordle board with empty cell placeholders and displays the alphabet keyboard below it
   void PrintBoard () {
      for (int row = 0; row < 6; row++)
         for (int col = 0; col < 5; col++)
            ReplaceChar (col * columnSpacing, row * rowSpacing, row == 0 && col == 0 ? '\u25cc' : '\u00b7');
      SetCursorPosition (0, 6 * rowSpacing);
      char letter = 'A';
      for (int row = 0; row < 3; row++) {
         int rowSize = row == 2 ? 8 : 9;
         for (int col = 0; col < rowSize; col++) Write ($"{letter++}  ");
         WriteLine ();
      }
      SetCursorPosition (0, 0);
   }

   // Prints the specified message in the given color at the designated console row
   void PrintMessage (string msg, ConsoleColor clr = ConsoleColor.White) {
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
   string[] availableWords;
   string targetWord;
   int currentRow = 0, currentColumn = 0, totalChances = 6, wordSize = 5, rowSpacing = 2, columnSpacing = 6;
   List<char> guessedLetters = [];
   #endregion
}
#endregion