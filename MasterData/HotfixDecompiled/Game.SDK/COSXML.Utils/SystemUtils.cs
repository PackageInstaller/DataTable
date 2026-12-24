namespace COSXML.Utils
{
	public class SystemUtils
	{
		public static void getMemorySize()
		{
			Console.WriteLine("内存大小是:" + (double)Process.GetCurrentProcess().WorkingSet64 / 1048576.0 + "MB");
		}

		public static bool DeleteFileByFileName(string fileName)
		{
			if (File.Exists(fileName))
			{
				File.Delete(fileName);
				return true;
			}
			return false;
		}

		public static string CreateFileByParam(string path, string filename, long size)
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string text = Path.Combine(path, filename);
			if (!File.Exists(text))
			{
				FileStream fileStream = new FileStream(text, FileMode.Create);
				fileStream.SetLength(size);
				path = fileStream.Name;
				fileStream.Close();
			}
			return text;
		}

		public static void GetThrand()
		{
			Console.WriteLine("当前进程的线程数量: " + Process.GetCurrentProcess().Threads.Count);
		}
	}
}
