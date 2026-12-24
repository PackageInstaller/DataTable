namespace Exceptionless.Utility
{
	public static class PathHelper
	{
		private const string DATA_DIRECTORY = "|DataDirectory|";

		public static string ExpandPath(string sourceFile)
		{
			if (string.IsNullOrEmpty(sourceFile))
			{
				return sourceFile;
			}
			if (!sourceFile.StartsWith("|DataDirectory|", StringComparison.OrdinalIgnoreCase))
			{
				return Path.GetFullPath(sourceFile);
			}
			string dataDirectory = GetDataDirectory();
			int length = "|DataDirectory|".Length;
			if (sourceFile.Length <= length)
			{
				return dataDirectory;
			}
			string text = sourceFile.Substring(length);
			char c = text[0];
			if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar)
			{
				text = text.Substring(1);
			}
			return Path.GetFullPath(Path.Combine(dataDirectory, text));
		}

		public static string GetDataDirectory()
		{
			string text = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
			if (string.IsNullOrEmpty(text))
			{
				text = AppDomain.CurrentDomain.BaseDirectory;
			}
			return Path.GetFullPath(text);
		}
	}
}
