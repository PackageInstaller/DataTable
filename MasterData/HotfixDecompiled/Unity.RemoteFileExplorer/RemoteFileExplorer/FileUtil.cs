namespace RemoteFileExplorer
{
	public class FileUtil
	{
		public static char SeparatorChar = '/';

		public static string Separator = SeparatorChar.ToString();

		public static string[] GetAllDirectories(string path)
		{
			string[] directories = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);
			string[] array = new string[directories.Length + 1];
			array[0] = path;
			for (int i = 1; i < array.Length; i++)
			{
				array[i] = directories[i - 1];
			}
			return array;
		}

		public static string[] GetAllFiles(string path)
		{
			return Directory.GetFiles(path, "*", SearchOption.AllDirectories);
		}

		public static string FixedPath(string path)
		{
			path = path.Replace("\\", Separator);
			if (path.EndsWith(Separator))
			{
				path = path.Substring(0, path.Length - 1);
			}
			return path;
		}

		public static string CombinePath(string path1, string path2)
		{
			if (string.IsNullOrEmpty(path2))
			{
				return path1;
			}
			if (path2.StartsWith(Separator))
			{
				return path1 + path2;
			}
			return path1 + Separator + path2;
		}

		public static string GetPathParent(string path)
		{
			return Directory.GetParent(path).ToString().Replace("\\", Separator);
		}

		public static string GetDirectoryName(string path)
		{
			return Path.GetDirectoryName(path).Replace("\\", Separator);
		}
	}
}
