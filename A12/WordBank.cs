// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordBank.cs
// Handles loading, selection and validation of Wordle words.
// ------------------------------------------------------------------------------------------------
using static ELetterStatus;

#region class WordBank ----------------------------------------------------------------------------
/// <summary>Loads and manages puzzle words and dictionary entries, selects random secret words,
/// validates guesses and calculates letter scores.</summary>
class WordBank {
   #region Constructors ---------------------------------------------
   /// <summary>Loads puzzle words and dictionary words from text files</summary>
   public WordBank () {
      mPuzzleWords.AddRange (
         File.ReadAllLines (Path.Join (AppContext.BaseDirectory, "puzzle-5.txt")));
      mDictionary.UnionWith (
         File.ReadAllLines (Path.Join (AppContext.BaseDirectory, "dict-5.txt")));
      mDictionary.UnionWith (mPuzzleWords);
   }
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Returns a randomly selected puzzle word </summary>
   public string GetRandomWord () =>
      mPuzzleWords[Random.Shared.Next (mPuzzleWords.Count)];

   /// <summary>Checks whether the given word exists in the dictionary</summary>
   public bool IsValidWord (string word) => mDictionary.Contains (word);

   /// <summary>Compares the guessed word with the answer and determines the status of each letter</summary>
   public static ELetterStatus[] ScoreGuess (string guess, string answer) {
      ELetterStatus[] result = new ELetterStatus[WordleView.WORDLENGTH];
      int[] remaining = new int[WordleView.LETTERS];
      for (int i = 0; i < WordleView.WORDLENGTH; i++) {
         result[i] = guess[i] == answer[i] ? CorrectPosition : NotInWord;
         if (result[i] == NotInWord) remaining[answer[i] - 'A']++;
      }
      for (int i = 0; i < WordleView.WORDLENGTH; i++) {
         if (result[i] == NotInWord && remaining[guess[i] - 'A'] > 0) {
            result[i] = WrongPosition;
            remaining[guess[i] - 'A']--;
         }
      }
      return result;
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly List<string> mPuzzleWords = [];       // Possible secret words
   readonly HashSet<string> mDictionary = [];     // All valid guess words
   #endregion
}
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