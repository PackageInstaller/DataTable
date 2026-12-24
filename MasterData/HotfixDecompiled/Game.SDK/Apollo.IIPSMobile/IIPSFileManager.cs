namespace Apollo.IIPSMobile
{
	public class IIPSFileManager
	{
		public static string CombinePath(string path, string fileName)
		{
			_ = string.Empty;
			return Path.Combine(path, fileName);
		}

		public static bool IsFileExist(string filePath)
		{
			return File.Exists(filePath);
		}

		public static string ReadAllText(string filePath)
		{
			string result = string.Empty;
			if (File.Exists(filePath))
			{
				using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					result = streamReader.ReadToEnd().ToString();
					streamReader.Close();
				}
				fileStream.Close();
			}
			return result;
		}
	}
}
