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
      mSecret = mWordBank.GetRandomWord ();
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the list of previously submitted valid guesses</summary>
   public IReadOnlyList<string> Guesses => mGuesses;

   /// <summary>Gets the word currently being typed</summary>
   public string Current => mCurrent;

   /// <summary>Gets the current feedback or error message</summary>
   public string Message => mMessage;

   /// <summary>Gets the current state of the game</summary>
   public EGameState State => mState;

   /// <summary>Gets the randomly selected secret word</summary>
   public string Secret => mSecret;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds a letter to the current guess if it is valid and the word has not reached the maximum length</summary>
   public void AddLetter (char ch) {
      ch = char.ToUpperInvariant (ch);
      if (ch is >= 'A' and <= 'Z' && mCurrent.Length < WordleView.WORDLENGTH) mCurrent += ch;

   }

   /// <summary>Removes the last letter from the current guess and clears the feedback message</summary>
   public void RemoveLetter () {
      mMessage = "";
      if (mCurrent.Length > 0) mCurrent = mCurrent[..^1];
   }

   /// <summary>Validates the submitted word, calculates letter scores, updates the keyboard status and checks the game result </summary>
   public void SubmitWord () {
      mMessage = "";
      if (!mWordBank.IsValidWord (mCurrent)) {
         mMessage = $"{mCurrent} is not a valid word.";
         return;
      }
      ELetterStatus[] scores = WordBank.ScoreGuess (mCurrent, mSecret);
      mGuesses.Add (mCurrent);
      mGuessScores.Add (scores);
      for (int i = 0; i < WordleView.WORDLENGTH; i++) {
         int k = mCurrent[i] - 'A';
         if (scores[i] > mKeyStatus[k]) mKeyStatus[k] = scores[i];
      }
      if (mCurrent == mSecret) mState = Won;
      else if (mGuesses.Count == WordleView.MAXTRIES) mState = Lost;
      mCurrent = "";
   }

   /// <summary>Gets the letter status at the specified row and column of the game board</summary>
   public ELetterStatus CellStatus (int row, int col) => mGuessScores[row][col];

   /// <summary>Gets the current status of the specified keyboard letter</summary>
   public ELetterStatus KeyStatus (char letter) => mKeyStatus[letter - 'A'];
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordBank mWordBank;                        // Source of puzzle and valid words
   EGameState mState;                                  // Current state of the game(starts as InProgress)
   string mSecret = "";                                // Randomly selected secret word
   string mCurrent = "";                               // Word currently being typed
   string mMessage = "";                               // Feedback or error message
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