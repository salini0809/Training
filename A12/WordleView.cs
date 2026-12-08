// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleView.cs
// Handles console input and displays the Wordle game interface.
// ------------------------------------------------------------------------------------------------
using System.Text;
using static ELetterStatus;
using static EGameState;
using static System.Console;
using static System.ConsoleColor;

#region class WordleView ------------------------------------------------------------------------------
/// <summary>Handles console-based user interaction, displays the Wordle game board and keyboard,
/// and processes player input through the ViewModel</summary>
class WordleView {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes a new Wordle game with the specified word bank</summary>
   public WordleView (WordleVM viewModel) => mVM = viewModel;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Initializes and runs the Wordle game, handling user input and updating the game board until the game ends</summary>
   public void Run () {
      OutputEncoding = Encoding.UTF8;
      CursorVisible = false;
      Clear ();
      DisplayBoard ();
      while (mVM.State == InProgress) {
         HandleKey (ReadKey (true));
         DisplayBoard ();
      }
      ReadKey (true);
      SetCursorPosition (0, EXITROW);
      CursorVisible = true;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Processes keyboard input and updates the current word
   void HandleKey (ConsoleKeyInfo key) {
      switch (key.Key) {
         case ConsoleKey.Backspace or ConsoleKey.LeftArrow: mVM.RemoveLetter (); break;
         case ConsoleKey.Enter: mVM.SubmitWord (); break;
         case var _ when char.IsAsciiLetter (key.KeyChar): mVM.AddLetter (key.KeyChar); break;
      }
   }

   // Gets the console color corresponding to the specified letter status
   ConsoleColor ColorFor (ELetterStatus status) => status switch {
      CorrectPosition => Green,
      WrongPosition => Blue,
      NotInWord => DarkGray,
      _ => White
   };

   // Clears the specified console row
   void ClearLine (int row) {
      SetCursorPosition (0, row);
      Write (new string (' ', WindowWidth - 1));
   }

   // Displays colored text at the specified console position
   void WriteAt (int left, int row, string text, ConsoleColor color) {
      SetCursorPosition (left, row);
      ForegroundColor = color;
      Write (text);
      ResetColor ();
   }

   // Displays text centered within the game board
   void WriteCentered (int left, int row, string text, ConsoleColor color) =>
       WriteAt (left + Math.Max (0, (WIDTH - text.Length) / 2), row, text, color);

   // Returns the character to display in the specified game board cell
   string CellText (int row, int col) {
      if (row < mVM.Guesses.Count) return mVM.Guesses[row][col].ToString ();
      if (row > mVM.Guesses.Count) return "\u00B7";
      if (col < mVM.Current.Length) return mVM.Current[col].ToString ();
      return col == mVM.Current.Length ? "\u25CC" : "\u00B7";
   }

   // Renders the game grid, on-screen keyboard and game messages
   void DisplayBoard () {
      int left = Math.Max (0, (WindowWidth - WIDTH) / 2);
      for (int r = 0; r < MAXTRIES; r++) {
         for (int c = 0; c < WORDLENGTH; c++) {
            string text = CellText (r, c);
            ConsoleColor color = r < mVM.Guesses.Count ? ColorFor (mVM.CellStatus (r, c)) : White;
            WriteAt (left + BOARDLEFT + c * BOARDSPACING, TOP + r, text, color);
         }
      }
      WriteAt (left, BOARDSEPERATORROW, sSeparator, DarkGray);
      for (int k = 0; k < LETTERS; k++) {
         char letter = (char)('A' + k);
         WriteAt (left + (k % KEYSPERROW) * KEYSPACING,
            KEYBOARDTOP + k / KEYSPERROW, letter.ToString (), ColorFor (mVM.KeyStatus (letter)));
      }
      ClearLine (MESSAGEROW);
      if (mVM.State != InProgress) {
         WriteAt (left, KEYBOARDSEPERATORROW, sSeparator, DarkGray);
         if (mVM.State == Won)
            WriteCentered (left, MESSAGEROW, $"You found the word in {mVM.Guesses.Count} " +
               $"{(mVM.Guesses.Count == 1 ? "try" : "tries")}.", Green);
         else
            WriteCentered (left, MESSAGEROW, $"Sorry - the word was {mVM.Secret}.", Yellow);
         WriteCentered (left, PROMPTROW, "Press any key to quit.", White);
      } else if (!string.IsNullOrEmpty (mVM.Message))
         WriteCentered (left, MESSAGEROW, mVM.Message, Yellow);
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordleVM mVM;                                     // Provides the current guesses, letter statuses and game state to the View
   static readonly string sSeparator = new ('\u2500', WIDTH); // Horizontal separator displayed between the game board and keyboard
   const int WIDTH = 25;                                      // Total width of the game display
   const int TOP = 1;                                         // Starting console row of the game DISPLAY
   const int KEYSPERROW = 7;                                  // Number of keyboard letters displayed in each row
   const int BOARDSPACING = 2;                                // Horizontal spacing between letters on the game board
   const int KEYSPACING = 4;                                  // Horizontal spacing between letters on the keyboard
   const int BOARDLEFT = 8;                                   // Horizontal offset of the game board from the left edge
   const int BOARDSEPERATORROW = TOP + 6;                     // Console row separating the game board from the keyboard
   const int KEYBOARDTOP = TOP + 7;                           // Starting console row of the on-screen keyboard
   const int KEYBOARDSEPERATORROW = TOP + 11;                 // Console row separating the keyboard from the game messages
   const int MESSAGEROW = TOP + 12;                           // Console row where game messages are displayed
   const int PROMPTROW = TOP + 14;                            // Console row where the user input prompt is displayed
   const int EXITROW = TOP + 16;                              // Console row where the cursor is positioned after the game ends
   public const int MAXTRIES = 6;                             // Maximum number of valid guesses
   public const int WORDLENGTH = 5;                           // Number of letters in every word
   public const int LETTERS = 26;                             // Total number of letters in the English alphabet
   #endregion
}
#endregion