// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleVM.cs
// Handles player input and provides game data for display
// ------------------------------------------------------------------------------------------------
using static EGameState;

#region class WordleVM ---------------------------------------------------------------------
/// <summary>Manages the Wordle game state, handles user input, validates guesses and updates letter scores</summary>
class WordleVM {
   #region Constructors ---------------------------------------------
   /// <summary>Initializes the ViewModel with the word bank and selects a random secret word</summary>
   public WordleVM (WordleGame game) => mGame = game;
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the word currently being typed</summary>
   public string Current { get; private set; } = "";

   /// <summary>Gets the current feedback or error message</summary>
   public string Message { get; private set; } = "";

   /// <summary>Gets the type of the current message</summary>
   public EMessageKind MessageKind { get; private set; }

   /// <summary>Gets the current state of the game</summary>
   public EGameState State => mGame.State;

   /// <summary>Gets the word length defined by the WordleGame</summary>
   public int WordLength => WordleGame.WordLength;

   /// <summary>Gets the maximum number of attempts defined by the WordleGame</summary>
   public int MaxTries => WordleGame.MaxTries;

   /// <summary>Gets the number of letters in the English alphabet defined by the WordleGame</summary>
   public int Letters => WordleGame.Letters;

   /// <summary>Notifies the View when display data changes</summary>
   public event Action? Changed;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds a letter to the current guess if it is valid and the word has not reached the maximum length</summary>
   public void AddLetter (char ch) {
      if (State != InProgress) return;
      Message = "";
      MessageKind = EMessageKind.None;
      ch = char.ToUpperInvariant (ch);
      if (ch is >= 'A' and <= 'Z' && Current.Length < WordleGame.WordLength) Current += ch;
      Changed?.Invoke ();
   }

   /// <summary>Removes the last letter from the current guess and clears the feedback message</summary>
   public void RemoveLetter () {
      if (State != InProgress) return;
      Message = "";
      MessageKind = EMessageKind.None;
      if (Current.Length > 0) Current = Current[..^1];
      Changed?.Invoke ();
   }

   /// <summary>Validates the submitted word, calculates letter scores, updates the keyboard status and checks the game result </summary>
   public void SubmitWord () {
      Message = "";
      MessageKind = EMessageKind.None;
      ESubmitResult result = mGame.Submit (Current);
      switch (result) {
         case ESubmitResult.Invalid:
            Message = $"{Current} is not a valid word.";
            MessageKind = EMessageKind.Error;
            break;
         case ESubmitResult.Accepted:
            Current = "";
            if (State == Won) {
               Message = $"You found the word in {mGame.Guesses.Count} " +
                  $"{(mGame.Guesses.Count == 1 ? "try" : "tries")}.";
               MessageKind = EMessageKind.Success;
            } else if (State == Lost) {
               Message = $"Sorry - the word was {mGame.Secret}.";
               MessageKind = EMessageKind.Info;
            }
            break;
      }
      Changed?.Invoke ();
   }

   /// <summary>Gets the character and letter status for the specified game board cell</summary>
   public (char Character, ELetterStatus Status) Cell (int row, int col) {
      if (row < mGame.Guesses.Count)
         return (mGame.Guesses[row][col], mGame.CellStatus (row, col));
      if (row > mGame.Guesses.Count || State != InProgress)
         return ('\u00B7', ELetterStatus.Unused);
      if (col < Current.Length)
         return (Current[col], ELetterStatus.Unused);
      return (col == Current.Length ? '\u25CC' : '\u00B7', ELetterStatus.Unused);
   }

   /// <summary>Gets the current status of the specified keyboard letter</summary>
   public ELetterStatus KeyStatus (char letter) => mGame.KeyStatus (letter);
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordleGame mGame; // Provides access to game rules and state
   #endregion
}
#endregion

#region enum EMessageKind -------------------------------------------------------------------------
/// <summary>Represents the type of message displayed to the player</summary>
enum EMessageKind { None, Error, Success, Info }
#endregion