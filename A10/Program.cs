// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Filename Parser
// Implement a filename parser that returns drive letter, folder name, filename and extension
// ------------------------------------------------------------------------------------------------
using static EState;

var testCases = new string[] { @"D:\ETC\NEW\IP.IO",
                               @"D:\\TEST.DLL",
                               @"\D:FILES\TEST.DLL",
                               @"D:FILES\TEST.DLL",
                               @"D:FILES\TEST.DLL",
                               @":FILES\TEST.DLL",
                               @"D:\FILES\TEST.DLL.DXF",
                               @"D\FILES\TEST.DLL",
                               @"D:\TEST.DLL",
                               @"D:\FILES\\TEST.DLL",
                               @"D:\D:\FILES\TEST.DLL.",
                               @"D:/FILES/TEST.DLL.",
                               @"CD:\FILES\TEST.DLL",
                               @"D:\FILES.DLL",
                               @"C:\ETC\DOCUMENTS\WORDS" ,
                               @"D:\FILES\TEST.DLL",
                               @"D:\FILES\TEST.\DLL",
                               @"C:\USERS\CLEMENT\SOLUTIONFILES\EVALUATOR\BIN\DEBUG\EVAL.DLL",
                               @"C:\ETC\DOCUMENTS\WORDS\GUIDELINES.TXT" ,
                               @"C:\USERS\CLEMENT\SOLUTIONFILES\EVALUATOR\BIN\DEBUG\EVAL.DLL",
                               @"E:\USERS\CLEMENT\DESKTOP\PRACTICEDRAWINGS\CBLOCKPART.PDG"
                             };
foreach (var path in testCases) {
   Console.WriteLine ($"Input: {path}");
   if (TryParse (path, out EFileInfo result))
      Console.WriteLine (result + "\n");
   else
      Console.WriteLine ("Invalid file path.\n");
}

bool TryParse (string path, out EFileInfo result) {
   result = default;
   EState state = A;
   Action action, none = () => { };
   char drive = '\0';
   List<string> folders = [];
   string file = "", extension = "", temp = "";
   foreach (char ch in path + '~') {
      (state, action) = (state, ch) switch {
         (A, >= 'A' and <= 'Z') => (B, () => drive = ch),
         (B, ':') => (C, none),
         (C, '\\') => (D, none),
         (D, >= 'A' and <= 'Z') => (D, () => temp += ch),
         (D, '\\') when temp.Length > 0 => (D, () => { folders.Add (temp); temp = ""; }),
         (D, '.') => (E, () => { file = temp; temp = ""; }),
         (E, >= 'A' and <= 'Z') => (E, () => temp += ch),
         (E, '~') => (F, () => extension = temp),
         _ => (Z, none)
      };
      if (state is Z) return false;
      action ();
   }
   result = new EFileInfo (drive, [.. folders], file, extension);
   return true;
}

struct EFileInfo (char drive, string[] folders, string file, string extension) {
   public override string ToString () => $"Drive: {drive}; Folder Name: {string.Join (", ", folders)}; File Name: {file}; Extension: {extension}";

   private string GetDebuggerDisplay () {
      return ToString ();
   }
}

enum EState { A, B, C, D, E, F, Z };