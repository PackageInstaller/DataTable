public static class FSPDebugerTool
{
	public static void InsertLogTrack(string baseDir, string pdbDir, string logTrackClass, string logTrackMacro, string[] excludeFiles = null)
	{
		baseDir = baseDir.Replace("\\", "/");
		pdbDir = baseDir.Replace("\\", "/");
		string[] files = Directory.GetFiles(baseDir, "*.cs", SearchOption.AllDirectories);
		LogTrackPdbFile logTrackPdbFile = new LogTrackPdbFile();
		LogTrackCSharp.SetLogTrackClass(logTrackClass);
		LogTrackCSharp.SetLogTrackMacro(logTrackMacro);
		HashSet<string> hashSet = new HashSet<string>();
		if (excludeFiles != null)
		{
			for (int i = 0; i < excludeFiles.Length; i++)
			{
				string item = excludeFiles[i].Replace("\\", "/");
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
		}
		for (int j = 0; j < files.Length; j++)
		{
			string text = files[j].Substring(baseDir.Length);
			if (!hashSet.Contains(text.Replace("\\", "/")))
			{
				LogTrackCSharp.InsertLogTrackCode(baseDir, text);
				LogTrackCSharp.HandleLogTrackMacro(baseDir, text);
				LogTrackCSharp.HashLogTrackCode(baseDir, text, logTrackPdbFile, LogHashType.OldHash);
				LogTrackCSharp.HashLogTrackCode(baseDir, text, logTrackPdbFile, LogHashType.NewHash);
			}
		}
		logTrackPdbFile.Save(pdbDir + "/LogPdb.pdb");
		logTrackPdbFile.SaveAsCSV(pdbDir + "/LogPdb.pdb.csv");
	}
}
