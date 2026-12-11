// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Initializes and connects the application components to start the Wordle game
// ------------------------------------------------------------------------------------------------
#region class Program -----------------------------------------------------------------------------
/// <summary>Serves as the entry point for the Wordle application</summary>
class Program {
   #region Methods --------------------------------------------------
   /// <summary>Creates a Wordle game instance and starts the game</summary>
   public static void Main () {
      try {
         WordBank wordBank = new ();
         WordleGame game = new (wordBank);
         WordleVM viewModel = new (game);
         WordleView view = new (viewModel);
         view.Run ();
      } catch (FileNotFoundException ex) {
         Console.WriteLine ($"Required file not found: {ex.FileName}");
      } catch (IOException ex) {
         Console.WriteLine ($"Unable to load word lists:{ex.Message}");
      }
   }
   #endregion
}
#endregion