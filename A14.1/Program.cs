// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------
#region class Program -----------------------------------------------------------------------------
/// <summary>Finds anagram groups from the word list, filters groups with multiple words,
/// sorts them by group size in descending order and displays the words alphabetically.</summary>
class Program {
   #region Methods --------------------------------------------------
   // Finds and displays anagram groups sorted by group size
   static void Main () {
      var anagrams = File.ReadLines (Path.Join (AppContext.BaseDirectory, "words.txt"))
                         .GroupBy (w => new string (w.Order ().ToArray ()))
                         .Where (g => g.Count () > 1)
                         .OrderByDescending (a => a.Count ());
      foreach (var group in anagrams)
         Console.WriteLine ($"{group.Count ()} {string.Join (" ", group.Order ())}");
   }
   #endregion
}
#endregion