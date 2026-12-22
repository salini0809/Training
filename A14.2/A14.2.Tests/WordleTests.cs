// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// MSTest tests for the Wordle game (WordBank, WordleGame, WordleVM) using WordleTestView
// ------------------------------------------------------------------------------------------------
using System.Diagnostics;

#region class WordleTests -------------------------------------------------------------------------
/// <summary>Tests keystrokes, Enter, Backspace, winning, losing and the empty board.
/// Each test forces a known secret word, simulates key presses through WordleTestView and compares the
/// text rendering of the board (colors shown as brackets) against a saved snapshot in TestData.</summary>
[TestClass]
public class WordleTests {
   #region Tests ----------------------------------------------------
   /// <summary>A new game shows an empty board: cursor in the first cell, no colors, no message</summary>
   [TestMethod]
   public void EmptyBoard () {
      var (view, vm, game) = Start ("CRANE");
      Assert.AreEqual (EGameState.InProgress, game.State);
      Assert.AreEqual ("", vm.Current);
      Assert.IsEmpty (game.Guesses);
      CheckBoard (view, "EmptyBoard.txt");
   }

   /// <summary>Letters (any case) are accepted, everything else is ignored, and a word never exceeds 5 letters</summary>
   [TestMethod]
   public void Keystrokes () {
      var (view, vm, _) = Start ("CRANE");
      view.Type ("cr");
      view.Type ("1 !");
      view.Press (ConsoleKey.UpArrow);
      view.Press (ConsoleKey.Tab);
      Assert.AreEqual ("CR", vm.Current);
      CheckBoard (view, "Keystrokes_1_Partial.txt");
      view.Type ("aneXYZ");
      Assert.AreEqual ("CRANE", vm.Current);
      CheckBoard (view, "Keystrokes_2_Full.txt");
   }

   /// <summary>Backspace and Left Arrow remove the last letter; on an empty word they do nothing</summary>
   [TestMethod]
   public void Backspace () {
      var (view, vm, _) = Start ("CRANE");
      view.Type ("SPE");
      view.Press (ConsoleKey.Backspace);
      Assert.AreEqual ("SP", vm.Current);
      CheckBoard (view, "Backspace_1_Partial.txt");
      view.Press (ConsoleKey.LeftArrow);
      Assert.AreEqual ("S", vm.Current);
      view.Press (ConsoleKey.Backspace, 5);
      Assert.AreEqual ("", vm.Current);
      CheckBoard (view, "EmptyBoard.txt");
   }

   /// <summary>Enter: ignored for an incomplete word, rejected for a non-word, scored (with colors on the
   /// grid and on the keyboard) for a valid word</summary>
   [TestMethod]
   public void Enter () {
      var (view, vm, game) = Start ("TEACH");
      view.Type ("SPE");
      string before = view.DisplayBoard ();
      view.Press (ConsoleKey.Enter);
      Assert.AreEqual (before, view.DisplayBoard ());
      Assert.IsEmpty (game.Guesses);
      view.Type ("AR");
      view.Press (ConsoleKey.Enter);
      Assert.HasCount (1, game.Guesses);
      Assert.AreEqual ("", vm.Current);
      CheckBoard (view, "Enter_1_Scored.txt");
      view.Type ("ZZZZZ");
      view.Press (ConsoleKey.Enter);
      Assert.HasCount (1, game.Guesses);
      Assert.AreEqual ("ZZZZZ is not a valid word.", vm.Message);
      Assert.AreEqual (EMessageKind.Error, vm.MessageKind);
      CheckBoard (view, "Enter_2_Invalid.txt");
      view.Press (ConsoleKey.Backspace, 5);
      Assert.AreEqual ("", vm.Message);
      view.Type ("TEARS");
      view.Press (ConsoleKey.Enter);
      Assert.HasCount (2, game.Guesses);
      Assert.AreEqual (EGameState.InProgress, game.State);
      CheckBoard (view, "Enter_3_Greens.txt");
   }

   /// <summary>Guessing the secret word ends the game with a success message</summary>
   [TestMethod]
   public void Won () {
      var (view, vm, game) = Start ("CRANE");
      Guess (view, "SPEAR");
      Guess (view, "CRANE");
      Assert.AreEqual (EGameState.Won, game.State);
      Assert.AreEqual ("You found the word in 2 tries.", vm.Message);
      Assert.AreEqual (EMessageKind.Success, vm.MessageKind);
      CheckBoard (view, "Won.txt");
      view.Type ("ABOUT");
      Assert.AreEqual ("", vm.Current);
      Assert.HasCount (2, game.Guesses);
      CheckBoard (view, "Won.txt");
   }

   /// <summary>Six wrong guesses end the game with a failure message that reveals the word. The secret
   /// has repeated letters, so the first guess also tests scoring of duplicate letters</summary>
   [TestMethod]
   public void Lost () {
      var (view, vm, game) = Start ("ABBEY");
      foreach (string word in new[] { "BOBBY", "ABOUT", "HOTEL", "MUSIC", "LIGHT", "WORLD" }) {
         Assert.AreEqual (EGameState.InProgress, game.State);
         Guess (view, word);
      }
      Assert.AreEqual (EGameState.Lost, game.State);
      Assert.AreEqual ("Sorry - the word was ABBEY.", vm.Message);
      Assert.AreEqual (EMessageKind.Info, vm.MessageKind);
      CheckBoard (view, "Lost.txt");
      view.Type ("ABBEY");
      view.Press (ConsoleKey.Enter);
      Assert.AreEqual (EGameState.Lost, game.State);
      Assert.HasCount (6, game.Guesses);
   }
   #endregion

   #region Implementation -------------------------------------------
   // Creates a game with a fixed secret word and connects the WordleVM and WordleTestView to it.
   static (WordleTestView View, WordleVM VM, WordleGame Game) Start (string secret) {
      WordleGame game = new (new WordBank (), secret);
      WordleVM vm = new (game);
      return (new WordleTestView (vm), vm, game);
   }

   // Types a Word and submit the guess
   void Guess (WordleTestView view, string word) {
      view.Type (word);
      view.Press (ConsoleKey.Enter);
   }

   // Saves the board and compares it with the expected output in TestData
   void CheckBoard (WordleTestView view, string name) {
      string actual = Path.Combine (AppContext.BaseDirectory, "Actual", name);
      string expected = Path.Combine (AppContext.BaseDirectory, "TestData", name);
      view.SaveBoard (actual);
      bool isEqual = CheckTextFilesEqual (expected, actual);
      string failureMessage =
         $"Board differs from {name}. Actual:\n{ReadAll (actual)}\nExpected:\n{ReadAll (expected)}";
      Assert.IsTrue (isEqual, failureMessage);
   }

   // Compares two files and opens WinMerge if they differ
   bool CheckTextFilesEqual (string f1, string f2) {
      if (Normalize (ReadAll (f1)) == Normalize (ReadAll (f2))) return true;
      try {
         using Process? p = Process.Start (@"C:\Program Files\WinMerge\WinMergeU.exe", $"\"{f1}\" \"{f2}\"");
         p?.WaitForExit ();
      } catch (Exception) { }
      return false;
   }

   // Reads and returns the contents of a file
   string ReadAll (string path) {
      using StreamReader reader = new (path);
      return reader.ReadToEnd ();
   }

   // Normalizes line endings and removes trailing blank lines
   string Normalize (string text) => text.Replace ("\r\n", "\n").TrimEnd ('\n', ' ');
   #endregion
}
#endregion