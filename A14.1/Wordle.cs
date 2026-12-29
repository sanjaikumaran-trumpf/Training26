// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Wordle Game - using file
// Implement a double-ended queue, which can write and read elements from both sides
// ------------------------------------------------------------------------------------------------
using System.Text;

#region Class Wordle ------------------------------------------------------------------------------
class Wordle {
   #region Constructor ----------------------------------------------
   public Wordle () {
      wordList = File.ReadAllLines ("./Data/word_list.txt");
      targetWord = "ABOVE";
   }
   #endregion

   #region Implementation -------------------------------------------
   /// <summary>Add valid alphabetical characters to the current guess</summary>
   public void AddCharacter (char inputChar) {
      inputChar = char.ToUpperInvariant (inputChar);
      if (inputChar is < 'A' or > 'Z' || currentRow >= totalChances || currentCol >= wordSize)
         return;
      string[] lines = File.ReadAllLines ("./test.txt");
      char[] currentLine = lines[currentRow].ToCharArray ();
      currentLine[(currentCol * CellSize) + 1] = inputChar;
      currentCol++;
      if (currentCol < wordSize)
         currentLine[(currentCol * CellSize) + 1] = '\u25cc';
      lines[currentRow] = new string (currentLine);
      File.WriteAllLines ("./test.txt", lines, Encoding.UTF8);
   }

   /// <summary>Handle backspace to remove the last entered character</summary>summary>
   public void HandleBackspace (int times = 1) {
      while (times-- > 0 && currentCol > 0) {
         string[] lines = File.ReadAllLines ("./test.txt");
         char[] currentLine = lines[currentRow].ToCharArray ();
         currentCol--;
         currentLine[(currentCol * CellSize) + 1] = '\u25cc';
         if (currentCol + 1 < wordSize)
            currentLine[((currentCol + 1) * CellSize) + 1] = '\u00b7';
         lines[currentRow] = new string (currentLine);
         File.WriteAllLines ("./test.txt", lines, Encoding.UTF8);
      }
   }

   /// <summary>Checks whether the given string exists in the available word list</summary>
   public bool IsWord (string givenWord) => givenWord.Length == wordSize && wordList.Contains (givenWord);

   /// <summary>Draws the Wordle board with empty cell placeholders and displays the alphabet keyboard below it</summary>
   public void PrintBoard () {
      using StreamWriter writer = new ("./test.txt", false, Encoding.UTF8);
      for (int row = 0; row < totalChances; row++) {
         for (int col = 0; col < wordSize; col++)
            writer.Write (row == 0 && col == 0 ? " ◌  " : " ·  ");
         writer.WriteLine ();
      }
      writer.WriteLine ("-----------------------------------");
      char letter = 'A';
      for (int row = 0; row < 3; row++) {
         int rowSize = row == 2 ? 8 : 9;
         for (int col = 0; col < rowSize; col++)
            writer.Write ($" {letter++}  ");
         writer.WriteLine ();
      }
   }

   /// <summary>Prints the specified message at the designated row</summary>
   public void PrintMsg (string msg) {
      string[] lines = File.ReadAllLines ("./test.txt");
      if (lines.Length <= totalChances + 5)
         Array.Resize (ref lines, totalChances + 6);
      lines[totalChances + 5] = msg;
      File.WriteAllLines ("./test.txt", lines, Encoding.UTF8);
   }

   /// <summary>Submit and evaluate the guess when Enter is pressed</summary>
   public bool SubmitGuess () {
      string[] lines = File.ReadAllLines ("./test.txt");
      char[] currentLine = lines[currentRow].ToCharArray ();
      string guess = new ([.. currentLine.Where (ch => ch is >= 'A' and <= 'Z')]);
      if (!IsWord (guess)) {
         PrintMsg ("Invalid word. Please enter a valid word.");
         return false;
      }
      currentCol = 0;
      char[] remaining = targetWord.ToCharArray ();
      // Mark correct letters in the correct positions
      for (int i = 0; i < wordSize; i++) {
         int index = i * CellSize;
         char ch = currentLine[index + 1];
         if (ch != targetWord[i]) continue;
         currentLine[index] = '{';
         currentLine[index + 2] = '}';
         remaining[i] = '\0';
      }
      // Mark misplaced and incorrect letters
      for (int i = 0; i < wordSize; i++) {
         int index = i * CellSize;
         char ch = currentLine[index + 1];
         if (currentLine[index] != '{') {
            int match = Array.IndexOf (remaining, ch);
            bool exists = match != -1;
            currentLine[index] = exists ? '[' : '(';
            currentLine[index + 2] = exists ? ']' : ')';
            if (exists) remaining[match] = '\0';
         }
         // Update keyboard status
         int keyboardRow = 6 + (ch > 'R' ? 3 : ch > 'I' ? 2 : 1);
         int keyboardCol = (ch - 'A') % 9 * CellSize;
         char[] keyboard = lines[keyboardRow].ToCharArray ();
         if (keyboard[keyboardCol] is not ('{' or '[') || currentLine[index] is '{' or '[') {
            keyboard[keyboardCol] = currentLine[index];
            keyboard[keyboardCol + 2] = currentLine[index + 2];
         }
         lines[keyboardRow] = new string (keyboard);
      }
      lines[currentRow] = new string (currentLine);
      File.WriteAllLines ("./test.txt", lines, Encoding.UTF8);
      if (currentLine.Where ((_, i) => i % CellSize == 0).Count (ch => ch == '{') == wordSize) {
         PrintMsg ("Congratulations! You've guessed the word correctly!");
         return true;
      }
      if (currentRow == totalChances - 1) {
         PrintMsg ("You've run out of attempts! The correct word was: " + targetWord);
         return false;
      }
      currentRow++;
      return false;
   }
   #endregion

   #region Private Data ---------------------------------------------
   string[] wordList;
   string targetWord;
   const int CellSize = 4, totalChances = 6, wordSize = 5;
   int currentRow = 0, currentCol = 0;
   #endregion
}
#endregion