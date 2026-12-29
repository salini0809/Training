// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTestView.cs
// Test replacement for WordleView: same key handling, but the board is rendered as text with
// brackets instead of console colors, so it can be saved to a file and compared.
// ------------------------------------------------------------------------------------------------
using System.Text;
using static ELetterStatus;
using static EGameState;

#region class WordleTestView ----------------------------------------------------------------------
/// <summary>Simulates WordleView input handling and renders the board as text
/// so that test results can be saved and compared with expected output.</summary>
class WordleTestView {
   #region Constructor ----------------------------------------------
   /// <summary>Creates a test view connected to the specified ViewModel.</summary>
   public WordleTestView (WordleVM viewModel) => mVM = viewModel;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Same key handling as WordleView.HandleKey (made public so tests can simulate key presses)</summary>
   public void HandleKey (ConsoleKeyInfo key) {
      switch (key.Key) {
         case ConsoleKey.Backspace or ConsoleKey.LeftArrow: mVM.RemoveLetter (); break;
         case ConsoleKey.Enter: mVM.SubmitWord (); break;
         case var _ when char.IsAsciiLetter (key.KeyChar): mVM.AddLetter (key.KeyChar); break;
      }
   }

   /// <summary>Simulates typing the specified text character by character</summary>
   public void Type (string text) {
      foreach (char ch in text) HandleKey (new ConsoleKeyInfo (ch, KeyFor (ch), false, false, false));
   }

   /// <summary>Simulates pressing a non-character key such as Enter, Backspace, arrows</summary>
   public void Press (ConsoleKey key, int count = 1) {
      char ch = key switch { ConsoleKey.Enter => '\r', ConsoleKey.Backspace => '\b', _ => '\0' };
      for (int i = 0; i < count; i++) HandleKey (new ConsoleKeyInfo (ch, key, false, false, false));
   }

   /// <summary>Renders the board, keyboard and message as annotated text</summary>
   public string DisplayBoard () {
      StringBuilder sb = new ();
      for (int r = 0; r < mVM.MaxTries; r++) {
         for (int c = 0; c < mVM.WordLength; c++) {
            (char ch, ELetterStatus status) = mVM.Cell (r, c);
            sb.Append (Annotate (ch switch { '\u00B7' => '.', '\u25CC' => '*', _ => ch }, status));
         }
         AppendLine (sb);
      }
      AppendLine (sb);
      for (int k = 0; k < mVM.Letters; k++) {
         char letter = (char)('A' + k);
         sb.Append (Annotate (letter, mVM.KeyStatus (letter)));
         if (k % KEYSPERROW == KEYSPERROW - 1 || k == mVM.Letters - 1) AppendLine (sb);
      }
      AppendLine (sb);
      sb.Append (mVM.Message).Append ('\n');
      if (mVM.State != InProgress) sb.Append ("Press any key to quit.\n");
      return sb.ToString ();
   }

   /// <summary>Saves the rendered board to a text file</summary>
   public void SaveBoard (string path) {
      Directory.CreateDirectory (Path.GetDirectoryName (Path.GetFullPath (path))!);
      using StreamWriter writer = new (path, false, new UTF8Encoding (false));
      writer.Write (DisplayBoard ());
   }
   #endregion

   #region Implementation -------------------------------------------
   // Wraps a character in brackets according to its status
   string Annotate (char ch, ELetterStatus status) => status switch {
      CorrectPosition => $"{{{ch}}}",
      WrongPosition => $"[{ch}]",
      NotInWord => $"({ch})",
      _ => $" {ch} "
   };

   // Ends the current line, dropping trailing spaces so the expected files stay clean
   void AppendLine (StringBuilder sb) {
      while (sb.Length > 0 && sb[^1] == ' ') sb.Length--;
      sb.Append ('\n');
   }

   // Gets the ConsoleKey that matches a typed character
   ConsoleKey KeyFor (char ch) => ch switch {
      >= 'a' and <= 'z' => (ConsoleKey)(ch - 'a' + 'A'),
      >= 'A' and <= 'Z' or >= '0' and <= '9' => (ConsoleKey)ch,
      ' ' => ConsoleKey.Spacebar,
      _ => 0
   };
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordleVM mVM;      // Provides the guesses, letter statuses and game state
   const int KEYSPERROW = 7;   // Same keyboard layout as WordleView
   #endregion
}
#endregion