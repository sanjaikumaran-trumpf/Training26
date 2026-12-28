// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Anagrams
// Write a program to identify, group and sort anagrams from a given list of words
// ------------------------------------------------------------------------------------------------

#region Class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   static void Main () {
      var lines = File.ReadAllLines ("./Data/word_list.txt");
      Dictionary<string, List<string>> anagrams = [];
      foreach (var word in lines) {
         int[] freq = new int[26];
         foreach (var ch in word)
            freq[ch - 'A']++;
         string key = string.Join (",", freq);
         if (!anagrams.TryGetValue (key, out var group))
            anagrams[key] = group = [];
         group.Add (word);
      }
      foreach (var item in anagrams.Where (x => x.Value.Count > 1).OrderByDescending (x => x.Value[0].Length)) {
         Console.Write (item.Value[0].Length);
         foreach (var item1 in item.Value.OrderBy (x => x))
            Console.Write ($" {item1}");
         Console.WriteLine ();
      }
   }
   #endregion
}
#endregion