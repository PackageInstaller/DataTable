namespace Game.BaseExt.Module.FileStreamReader
{
	public class EditorLogicAnimationLoader : IFileStreamReader
	{
		private byte[] _temp = new byte[ExprUtility.Multiply((887265251), (-1691547712))];

		private Dictionary<short, FileStream> _fileIndex2FileStream = new Dictionary<short, FileStream>();

		private string _rootPath = string.Empty;

		public EditorLogicAnimationLoader(string rootPath)
		{
			_rootPath = rootPath;
		}

		public void MkDir(string path)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Directory.Exists(path))
					{
						break;
					}
					return;
				case 0:
					Directory.CreateDirectory(path);
					return;
				}
				num = 0;
			}
		}

		public byte[] LoadFromFile(short fileIndex, long position, int length)
		{
			int num = 1;
			FileStream fileStream = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((_temp.Length >= length) ? 0 : 3);
					break;
				default:
					fileStream = _fileIndex2FileStream[fileIndex];
					fileStream.Seek(position, (SeekOrigin)(0));
					goto IL_0079;
				case 3:
					_temp = new byte[ExprUtility.Multiply((_temp.Length), (2))];
					goto IL_0079;
				case 0:
					{
						fileStream.Read(_temp, ExprUtility.Multiply((-1691519837), (0)), length);
						return _temp;
					}
					IL_0079:
					num = 2;
					break;
				}
			}
		}

		public void CopyFile(short fileIndex, string sourcePath, string targetPath)
		{
		}

		public void CloseFile(int fileIndex)
		{
		}

		public byte[] LoadAllBytes(short fileIndex)
		{
			FileStream fileStream = _fileIndex2FileStream[fileIndex];
			fileStream.Seek(0, (SeekOrigin)ExprUtility.Multiply((-1691519837), (0)));
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, (int)fileStream.Length);
			return array;
		}

		public int GetFileLength(short fileIndex)
		{
			return (int)_fileIndex2FileStream[fileIndex].Length;
		}

		public void LoadAllBytes(short fileIndex, byte[] buffer, int length)
		{
			FileStream fileStream = _fileIndex2FileStream[fileIndex];
			fileStream.Seek(ExprUtility.Multiply((-1691519837), (0)), (SeekOrigin)(0));
			fileStream.Read(buffer, 0, length);
		}

		public int OpenFile(int fileIndex, string filePath)
		{
			int num = 1;
			FileStream fileStream = default;
			while (true)
			{
				switch (num)
				{
				default:
					fileStream = File.Open(filePath, (FileMode)3);
					if (fileStream == null)
					{
						return -1;
					}
					break;
				case 0:
					_fileIndex2FileStream[(short)fileIndex] = fileStream;
					return ExprUtility.Multiply((-1691519837), (0));
				}
				num = 0;
			}
		}

		public void Release()
		{
			switch (0)
			{
			default:
			{
				Dictionary<short, FileStream>.Enumerator enumerator = _fileIndex2FileStream.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						enumerator.Current.Value.Close();
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public int GetFileIndexByName(string fileName)
		{
			return -1;
		}
	}
}
