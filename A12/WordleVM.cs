// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleVM.cs
// Manages game state, processes guesses and maintains letter scores.
// ------------------------------------------------------------------------------------------------
using static EGameState;

#region class WordleVM ---------------------------------------------------------------------
/// <summary>Manages the Wordle game state, handles user input, validates guesses and updates letter scores</summary>
class WordleVM {
   #region Constructors ---------------------------------------------
   /// <summary>Initializes the ViewModel with the word bank and selects a random secret word</summary>
   public WordleVM (WordBank wordBank) {
      mWordBank = wordBank;
      Secret = mWordBank.GetRandomWord ();
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the list of previously submitted valid guesses</summary>
   public IReadOnlyList<string> Guesses => mGuesses;

   /// <summary>Gets the word currently being typed</summary>
   public string Current { get; private set; } = "";

   /// <summary>Gets the current feedback or error message</summary>
   public string Message { get; private set; } = "";

   /// <summary>Gets the current state of the game</summary>
   public EGameState State { get; private set; }

   /// <summary>Gets the randomly selected secret word</summary>
   public string Secret {  get; private set; }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds a letter to the current guess if it is valid and the word has not reached the maximum length</summary>
   public void AddLetter (char ch) {
      Message = "";
      ch = char.ToUpperInvariant (ch);
      if (ch is >= 'A' and <= 'Z' && Current.Length < WordleView.WORDLENGTH) Current += ch;

   }

   /// <summary>Removes the last letter from the current guess and clears the feedback message</summary>
   public void RemoveLetter () {
      Message = "";
      if (Current.Length > 0) Current = Current[..^1];
   }

   /// <summary>Validates the submitted word, calculates letter scores, updates the keyboard status and checks the game result </summary>
   public void SubmitWord () {
      Message = "";
      if (Current.Length != 5) return;
      if (!mWordBank.IsValidWord (Current)) {
         Message = $"{Current} is not a valid word.";
         return;
      }
      ELetterStatus[] scores = WordBank.ScoreGuess (Current, Secret);
      mGuesses.Add (Current);
      mGuessScores.Add (scores);
      for (int i = 0; i < WordleView.WORDLENGTH; i++) {
         int k = Current[i] - 'A';
         if (scores[i] > mKeyStatus[k]) mKeyStatus[k] = scores[i];
      }
      if (Current == Secret) State = Won;
      else if (mGuesses.Count == WordleView.MAXTRIES) State = Lost;
      Current = "";
   }

   /// <summary>Gets the letter status at the specified row and column of the game board</summary>
   public ELetterStatus CellStatus (int row, int col) => mGuessScores[row][col];

   /// <summary>Gets the current status of the specified keyboard letter</summary>
   public ELetterStatus KeyStatus (char letter) => mKeyStatus[letter - 'A'];
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordBank mWordBank;                        // Source of puzzle and valid words
   readonly List<string> mGuesses = [];                // Submitted valid guesses
   readonly List<ELetterStatus[]> mGuessScores = [];   // Letter colors for submitted guesses
   readonly ELetterStatus[] mKeyStatus = new ELetterStatus[WordleView.LETTERS];// Best status of each keyboard letter
   #endregion
}
#endregion

#region enum EGameState ---------------------------------------------
/// <summary>Represents the current state of the Wordle game</summary>
enum EGameState { InProgress, Won, Lost }
#endregion