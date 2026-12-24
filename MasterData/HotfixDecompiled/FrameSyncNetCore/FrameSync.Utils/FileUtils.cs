namespace FrameSync.Utils
{
	public class FileUtils
	{
		public static bool EnableNotExistLog = true;

		public static byte[] ReadFile(string fullpath)
		{
			byte[] array = null;
			if (File.Exists(fullpath))
			{
				FileStream fileStream = null;
				try
				{
					fileStream = new FileStream(fullpath, FileMode.Open, FileAccess.Read);
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
				}
				catch (Exception ex)
				{
					Debuger.LogError("ReadFile() Path:{0}, Error:{1}", fullpath, ex.Message);
				}
				finally
				{
					fileStream?.Close();
				}
			}
			else if (EnableNotExistLog)
			{
				Debuger.LogError("ReadFile() File is Not Exist: {0}", fullpath);
			}
			return array;
		}

		public static MarshalBuffer ReadFileMarshal(string fullpath)
		{
			MarshalBuffer marshalBuffer = null;
			if (File.Exists(fullpath))
			{
				FileStream fileStream = null;
				try
				{
					fileStream = new FileStream(fullpath, FileMode.Open, FileAccess.Read);
					marshalBuffer = new MarshalBuffer((int)fileStream.Length);
					marshalBuffer.Write(fileStream);
				}
				catch (Exception ex)
				{
					Debuger.LogError("ReadFile() Path:{0}, Error:{1}", fullpath, ex.Message);
				}
				finally
				{
					fileStream?.Close();
				}
			}
			else if (EnableNotExistLog)
			{
				Debuger.LogError("ReadFile() File is Not Exist: {0}", fullpath);
			}
			return marshalBuffer;
		}

		public static string[] ReadFileLines(string fullpath)
		{
			List<string> list = new List<string>();
			if (File.Exists(fullpath))
			{
				StreamReader streamReader = null;
				try
				{
					streamReader = new StreamReader(fullpath);
					while (streamReader.Peek() > 0)
					{
						list.Add(streamReader.ReadLine());
					}
				}
				catch (Exception ex)
				{
					Debuger.LogError("ReadFileLines() Path:{0}, Error:{1}", fullpath, ex.Message);
				}
				finally
				{
					streamReader?.Close();
				}
			}
			else if (EnableNotExistLog)
			{
				Debuger.LogError("ReadFileLines() File is Not Exist: {0}", fullpath);
			}
			return list.ToArray();
		}

		public static string ReadString(string fullpath)
		{
			byte[] array = ReadFile(fullpath);
			if (array != null)
			{
				return Encoding.UTF8.GetString(array);
			}
			return null;
		}

		public static string ReadStringASCII(string fullpath)
		{
			byte[] array = ReadFile(fullpath);
			if (array != null)
			{
				return Encoding.ASCII.GetString(array);
			}
			return "";
		}

		public static int SaveFile(string fullpath, byte[] content)
		{
			if (content == null)
			{
				content = new byte[0];
			}
			string parentDir = PathUtils.GetParentDir(fullpath);
			if (!Directory.Exists(parentDir))
			{
				try
				{
					Directory.CreateDirectory(parentDir);
				}
				catch (Exception ex)
				{
					Debuger.LogError("SaveFile() CreateDirectory Error! Dir:{0}, Error:{1}", parentDir, ex.Message);
					return -1;
				}
			}
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(fullpath, FileMode.Create, FileAccess.Write);
				fileStream.Write(content, 0, content.Length);
			}
			catch (Exception ex2)
			{
				Debuger.LogError("SaveFile() Path:{0}, Error:{1}", fullpath, ex2.Message);
				fileStream.Close();
				return -1;
			}
			fileStream.Close();
			return content.Length;
		}

		public static int SaveFile(string fullpath, string content)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(content);
			return SaveFile(fullpath, bytes);
		}

		public static List<string> GetFileFullNames(string dir, SearchOption option, string searchPattern, string[] listIgnoredSuffix = null)
		{
			List<string> list = new List<string>();
			List<FileInfo> files = GetFiles(dir, option, searchPattern, listIgnoredSuffix);
			for (int i = 0; i < files.Count; i++)
			{
				list.Add(files[i].FullName);
			}
			return list;
		}

		public static List<string> GetFileNames(string dir, SearchOption option, string searchPattern, string[] listIgnoredSuffix = null)
		{
			List<string> list = new List<string>();
			List<FileInfo> files = GetFiles(dir, option, searchPattern, listIgnoredSuffix);
			for (int i = 0; i < files.Count; i++)
			{
				list.Add(files[i].Name);
			}
			return list;
		}

		public static List<FileInfo> GetFiles(string dir, SearchOption option, string searchPattern, string[] listIgnoredSuffix = null)
		{
			List<FileInfo> list = new List<FileInfo>();
			if (Directory.Exists(dir))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(dir);
				FileInfo[] files = directoryInfo.GetFiles(searchPattern, option);
				int num = files.Length;
				for (int i = 0; i < num; i++)
				{
					FileInfo fileInfo = files[i];
					if (listIgnoredSuffix != null)
					{
						int num2 = listIgnoredSuffix.Length;
						for (int j = 0; j < num2; j++)
						{
							if (fileInfo.FullName.EndsWith(listIgnoredSuffix[i]))
							{
							}
						}
					}
					list.Add(fileInfo);
				}
			}
			return list;
		}

		public static void EnsureDirectory(string dirPath)
		{
			dirPath = dirPath.Replace('\\', '/');
			string[] array = dirPath.Split(new char[1] { '/' });
			string text = "";
			for (int i = 0; i < array.Length; i++)
			{
				text = text + array[i] + "/";
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
			}
		}

		public static void EnsureFileDirectory(string filePath)
		{
			filePath = filePath.Replace('\\', '/');
			string[] array = filePath.Split(new char[1] { '/' });
			string text = "";
			for (int i = 0; i < array.Length - 1; i++)
			{
				text = text + array[i] + "/";
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
			}
		}

		public static bool Copy(string srcPath, string dstPath)
		{
			if (!File.Exists(srcPath))
			{
				return false;
			}
			EnsureFileDirectory(dstPath);
			try
			{
				File.Copy(srcPath, dstPath);
				return true;
			}
			catch (Exception ex)
			{
				Debuger.LogError(ex.Message);
			}
			return false;
		}
	}
}
