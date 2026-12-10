// ------------------------------------------------------------------------------------------------
// Training 2026
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Filename Parser
// Implement a filename parser that returns drive letter, folder name, filename and extension
// ------------------------------------------------------------------------------------------------
using static EState;

string filePath = @"C:\FOLDER\FILE.EXT\";
try {
   var (Drive, Folder, File, Extension) = ExtractFilePath (filePath);
   Console.WriteLine ($"Drive: {Drive}, Folder Name: {Folder}, File Name: {File}, Extension: {Extension}");
} catch (Exception ex) {
   Console.WriteLine (ex);
}

(char Drive, string Folder, string File, string Extension) ExtractFilePath (string filePath) {
   EState state = A;
   Action action, none = () => { };
   char driveLetter = '\0';
   string folderName = "", fileName = "", extension = "", tempNameStore = "";
   foreach (char ch in filePath + '~') {
      (state, action) = (state, ch) switch {
         (A, >= 'A' and <= 'Z') => (B, () => { driveLetter = ch; }),
         (B, ':') => (C, none),
         (C, '\\') => (D, none),
         (D, >= 'A' and <= 'Z') => (D, () => { tempNameStore += ch; }),
         (D, '\\') when tempNameStore.Length > 0 => (D, () => { folderName = tempNameStore; tempNameStore = ""; }),
         (D, '.') => (E, () => { fileName = tempNameStore; tempNameStore = ""; }),
         (E, >= 'A' and <= 'Z') => (E, () => { tempNameStore += ch; }),
         (E, '~') => (F, () => { extension = tempNameStore; }),
         _ => (Z, none)
      };
      if (state is Z) throw new Exception ("Invalid file path");
      action ();
   }
   return (driveLetter, folderName, fileName, extension);
}

enum EState { A, B, C, D, E, F, Z };