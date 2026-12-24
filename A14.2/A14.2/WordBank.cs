// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordBank.cs
// Loads puzzle and dictionary words, selects random words and validates guesses
// ------------------------------------------------------------------------------------------------
using System.Reflection;

#region class WordBank ----------------------------------------------------------------------------
/// <summary>Loads and manages puzzle words and dictionary entries, selects random secret words,
/// validates guesses and calculates letter scores.</summary>
class WordBank {
   #region Constructors ---------------------------------------------
   /// <summary>Loads puzzle words and dictionary words from the resources embedded in the assembly</summary>
   public WordBank () {
      mPuzzleWords.AddRange (LoadStrings ("puzzle-5.txt"));
      mDictionary.UnionWith (LoadStrings ("dict-5.txt"));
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

   #region Implementation -------------------------------------------
   // Reads all the words from a text file embedded in this assembly as a resource.
   // The resource name is set by LogicalName in the .csproj (same as the file name).
   static string[] LoadStrings (string file) {
      Assembly assembly = typeof (WordBank).Assembly;
      using Stream stream = assembly.GetManifestResourceStream (file)
         ?? throw new FileNotFoundException ("Embedded resource not found", file);
      using StreamReader reader = new (stream);
      return reader.ReadToEnd ().Split ('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
   }
   #endregion

   #region Private Data ---------------------------------------------
   readonly List<string> mPuzzleWords = [];       // Possible secret words
   readonly HashSet<string> mDictionary = [];     // All valid guess words
   #endregion
}
#endregion