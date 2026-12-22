// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleGame.cs
// Manages game rules, processes guesses and maintains the game state
// ------------------------------------------------------------------------------------------------
using static ELetterStatus;
using static EGameState;
using System.Diagnostics.CodeAnalysis;

#region class WordleGame --------------------------------------------------------------------------
/// <summary>Manages Wordle game rules, processes guesses, calculates letter scores and tracks game state</summary>
class WordleGame {
   #region Constructors ---------------------------------------------
   /// <summary>Initializes a new game and selects a random secret word</summary>
   public WordleGame (WordBank wordBank) : this (wordBank, wordBank.GetRandomWord ()) { }

   /// <summary>Initializes a new game with the given secret word</summary>
   public WordleGame (WordBank wordBank, string secret) {
      mWordBank = wordBank;
      Secret = secret;
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets the list of previously submitted valid guesses</summary>
   public IReadOnlyList<string> Guesses => mGuesses;

   /// <summary>Gets the current state of the game</summary>
   public EGameState State { get; private set; }

   /// <summary>Gets the randomly selected secret word</summary>
   public string Secret { get; }

   /// <summary>Number of letters in every word</summary>
   public static int WordLength { get; } = 5;

   /// <summary>Maximum number of valid guesses</summary>
   public static int MaxTries { get; } = 6;

   /// <summary>Total number of letters in the English alphabet</summary>
   public static int Letters { get; } = 26;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Validates a guess, calculates letter scores and updates the game state</summary>
   public ESubmitResult Submit (string guess) {
      if (State != InProgress) return ESubmitResult.GameOver;
      if (guess.Length != WordLength) return ESubmitResult.Incomplete;
      if (!mWordBank.IsValidWord (guess)) return ESubmitResult.Invalid;
      ELetterStatus[] scores = ScoreGuess (guess, Secret);
      mGuesses.Add (guess);
      mGuessScores.Add (scores);
      for (int i = 0; i < WordLength; i++) {
         int k = guess[i] - 'A';
         if (scores[i] > mKeyStatus[k]) mKeyStatus[k] = scores[i];
      }
      if (guess == Secret) State = Won;
      else if (mGuesses.Count == MaxTries) State = Lost;
      return ESubmitResult.Accepted;
   }

   /// <summary>Compares the guessed word with the answer and determines the status of each letter</summary>
   public static ELetterStatus[] ScoreGuess (string guess, string answer) {
      ELetterStatus[] result = new ELetterStatus[WordLength];
      int[] remaining = new int[Letters];
      for (int i = 0; i < WordLength; i++) {
         result[i] = guess[i] == answer[i] ? CorrectPosition : NotInWord;
         if (result[i] == NotInWord) remaining[answer[i] - 'A']++;
      }
      for (int i = 0; i < WordLength; i++) {
         if (result[i] == NotInWord && remaining[guess[i] - 'A'] > 0) {
            result[i] = WrongPosition;
            remaining[guess[i] - 'A']--;
         }
      }
      return result;
   }

   /// <summary>Gets the letter status at the specified row and column</summary>
   public ELetterStatus CellStatus (int row, int col) => mGuessScores[row][col];

   /// <summary>Gets the current status of the specified keyboard letter</summary>
   public ELetterStatus KeyStatus (char letter) => mKeyStatus[letter - 'A'];
   #endregion

   #region Private Data ---------------------------------------------
   readonly WordBank mWordBank;                                      // Source of valid words
   readonly List<string> mGuesses = [];                              // Submitted valid guesses
   readonly List<ELetterStatus[]> mGuessScores = [];                 // Letter statuses for submitted guesses
   readonly ELetterStatus[] mKeyStatus = new ELetterStatus[Letters]; // Best status of each keyboard letter
   #endregion
}
#endregion

#region enum ESubmitResult ------------------------------------------------------------------------
/// <summary>Represents the result of submitting a guess</summary>
enum ESubmitResult { Incomplete, Invalid, Accepted, GameOver }
#endregion

#region enum EGameState ---------------------------------------------------------------------------
/// <summary>Represents the current state of the Wordle game</summary>
enum EGameState { InProgress, Won, Lost }
#endregion

#region enum ELetterStatus ------------------------------------------------------------------------
/// <summary>Represents the evaluation status of each letter in a Wordle guess</summary>
enum ELetterStatus {
   Unused = 0,
   NotInWord = 1,
   WrongPosition = 2,
   CorrectPosition = 3
}
#endregion