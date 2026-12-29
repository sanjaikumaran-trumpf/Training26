// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Wordle Game – Unit Testing
// Implement a test class to validate the functionality and expected outputs of all Wordle game methods.
// ------------------------------------------------------------------------------------------------

[TestClass]
public class WordleTests {
   #region Fields
   Wordle _game = null!;
   const string BoardFile = "./test.txt";
   const int MsgRow = 11;
   #endregion

   #region Test Initialization
   [TestInitialize]
   public void Setup () {
      _game = new Wordle ();
      _game.PrintBoard ();
   }
   #endregion

   #region Board Tests
   [TestMethod (DisplayName = "PrintBoard - Prints the game board and keyboard correctly")]
   public void PrintBoard_CreatesExpectedBoard () {
      string[] lines = ReadBoard ();
      int row = 0;
      Assert.AreEqual (" ◌   ·   ·   ·   ·  ", lines[row++]);
      while (row < 6)
         Assert.AreEqual (" ·   ·   ·   ·   ·  ", lines[row++]);
      Assert.AreEqual ("-----------------------------------", lines[row++]);
      Assert.AreEqual (" A   B   C   D   E   F   G   H   I  ", lines[row++]);
      Assert.AreEqual (" J   K   L   M   N   O   P   Q   R  ", lines[row++]);
      Assert.AreEqual (" S   T   U   V   W   X   Y   Z  ", lines[row]);
   }
   #endregion

   #region Word Validation Tests
   [TestMethod (DisplayName = "IsWord - Validates valid and invalid words")]
   public void IsWord_ValidatesWordsCorrectly () {
      Assert.IsTrue (_game.IsWord ("APPLE"));
      Assert.IsFalse (_game.IsWord ("XXXXX"));
      Assert.IsFalse (_game.IsWord ("APP"));
   }
   #endregion

   #region Character Input Tests
   [TestMethod (DisplayName = "AddCharacter - Adds valid characters and ignores invalid characters")]
   public void AddCharacter_AddsValidCharacters () {
      AddString ("ABO");
      Assert.AreEqual (" A   B   O   ◌   ·  ", ReadBoard ()[0]);
      AddString ("VtX-");
      Assert.AreEqual (" A   B   O   V   T  ", ReadBoard ()[0]);
   }

   [TestMethod (DisplayName = "HandleBackspace - Removes entered characters correctly")]
   public void HandleBackspace_RemovesCharactersCorrectly () {
      AddString ("ABO");
      Assert.AreEqual (" A   B   O   ◌   ·  ", ReadBoard ()[0]);
      _game.HandleBackspace ();
      Assert.AreEqual (" A   B   ◌   ·   ·  ", ReadBoard ()[0]);
      _game.HandleBackspace (2);
      Assert.AreEqual (" ◌   ·   ·   ·   ·  ", ReadBoard ()[0]);
      _game.HandleBackspace (4);
      Assert.AreEqual (" ◌   ·   ·   ·   ·  ", ReadBoard ()[0]);
   }
   #endregion

   #region Message Tests
   [TestMethod (DisplayName = "PrintMsg - Creates and updates the message")]
   public void PrintMsg_CreatesAndUpdatesMessage () {
      _game.PrintMsg ("text");
      Assert.AreEqual ("text", ReadBoard ()[MsgRow]);
      _game.PrintMsg ("new Text");
      Assert.AreEqual ("new Text", ReadBoard ()[MsgRow]);
      _game.PrintMsg ("Changed");
      _game.PrintMsg ("Again Changed");
      Assert.AreEqual ("Again Changed", ReadBoard ()[MsgRow]);
   }
   #endregion

   #region Successful Guess Tests
   [TestMethod (DisplayName = "SubmitGuess - Evaluates guesses and wins when the target word is found")]
   public void SubmitGuess_CorrectGuess_WinsGame () {
      AddString ("AboUT");
      Assert.AreEqual (" A   B   O   U   T  ", ReadBoard ()[0]);
      Assert.IsFalse (_game.SubmitGuess ());
      string[] lines = ReadBoard ();
      Assert.AreEqual ("{A} {B} {O} (U) (T) ", lines[0]);
      Assert.AreEqual ("{A} {B}  C   D   E   F   G   H   I  ", lines[7]);
      Assert.AreEqual (" J   K   L   M   N  {O}  P   Q   R  ", lines[8]);
      Assert.AreEqual (" S  (T) (U)  V   W   X   Y   Z  ", lines[9]);
      AddString ("AbovT");
      Assert.AreEqual (" A   B   O   V   T  ", ReadBoard ()[1]);
      Assert.IsFalse (_game.SubmitGuess ());
      Assert.AreEqual ("Invalid word. Please enter a valid word.", ReadBoard ()[MsgRow]);
      _game.HandleBackspace (5);
      foreach (string word in new[] { "ACUTE", "BRIEf", "Greed", "begin", "ABOVE" }) {
         AddString (word);
         _game.SubmitGuess ();
      }
      lines = ReadBoard ();
      Assert.AreEqual ("{A} (C) (U) (T) {E} ", lines[1]);
      Assert.AreEqual ("[B] (R) (I) [E] (F) ", lines[2]);
      Assert.AreEqual ("(G) (R) [E] (E) (D) ", lines[3]);
      Assert.AreEqual ("[B] [E] (G) (I) (N) ", lines[4]);
      Assert.AreEqual ("{A} {B} {O} {V} {E} ", lines[5]);
      Assert.AreEqual ("{A} {B} (C) (D) {E} (F) (G)  H  (I) ", lines[7]);
      Assert.AreEqual (" J   K   L   M  (N) {O}  P   Q  (R) ", lines[8]);
      Assert.AreEqual (" S  (T) (U) {V}  W   X   Y   Z  ", lines[9]);
      Assert.AreEqual ("Congratulations! You've guessed the word correctly!", lines[MsgRow]);
   }
   #endregion

   #region Failed Guess Tests
   [TestMethod (DisplayName = "SubmitGuess - Ends the game when all attempts are exhausted")]
   public void SubmitGuess_IncorrectGuesses_ExhaustAttempts () {
      AddString ("AboUT");
      Assert.AreEqual (" A   B   O   U   T  ", ReadBoard ()[0]);
      Assert.IsFalse (_game.SubmitGuess ());
      AddString ("AbovT");
      Assert.AreEqual (" A   B   O   V   T  ", ReadBoard ()[1]);
      Assert.IsFalse (_game.SubmitGuess ());
      Assert.AreEqual ("Invalid word. Please enter a valid word.", ReadBoard ()[MsgRow]);
      _game.HandleBackspace (5);
      foreach (string word in new[] { "ACUTE", "BRIEf", "Greed", "begin", "grown" }) {
         AddString (word);
         _game.SubmitGuess ();
      }
      string[] lines = ReadBoard ();
      Assert.AreEqual ("{A} (C) (U) (T) {E} ", lines[1]);
      Assert.AreEqual ("[B] (R) (I) [E] (F) ", lines[2]);
      Assert.AreEqual ("(G) (R) [E] (E) (D) ", lines[3]);
      Assert.AreEqual ("[B] [E] (G) (I) (N) ", lines[4]);
      Assert.AreEqual ("(G) (R) {O} (W) (N) ", lines[5]);
      Assert.AreEqual ("{A} [B] (C) (D) [E] (F) (G)  H  (I) ", lines[7]);
      Assert.AreEqual (" J   K   L   M  (N) {O}  P   Q  (R) ", lines[8]);
      Assert.AreEqual (" S  (T) (U)  V  (W)  X   Y   Z  ", lines[9]);
      Assert.AreEqual ("You've run out of attempts! The correct word was: ABOVE", lines[MsgRow]);
   }
   #endregion

   #region Helper Methods
   // Adds a string character by character
   private void AddString (string value) {
      foreach (char character in value)
         _game.AddCharacter (character);
   }

   // Reads the current game board
   private static string[] ReadBoard () {
      return File.ReadAllLines (BoardFile);
   }
   #endregion
}