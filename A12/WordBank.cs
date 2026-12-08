// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordBank.cs
// Loads puzzle and dictionary words, selects random words and validates guesses
// ------------------------------------------------------------------------------------------------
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
   #endregion

   #region Private Data ---------------------------------------------
   readonly List<string> mPuzzleWords = [];       // Possible secret words
   readonly HashSet<string> mDictionary = [];     // All valid guess words
   #endregion
}
#endregion