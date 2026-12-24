namespace Game.BaseExt.Module.FileStreamReader
{
	public class FileStreamReader : IFileStreamReader
	{
		private Dictionary<int, byte[]> _temp = new Dictionary<int, byte[]>();

		private Dictionary<short, FileStream> _fileIndex2FileStream = new Dictionary<short, FileStream>();

		public void MkDir(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Directory.CreateDirectory(path);
					return;
				}
				if (!Directory.Exists(path))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public int OpenFile(int fileIndex, string filePath)
		{
			FileStream fileStream = default;
						goto __obf_state_5_default;
			__obf_state_5_2:
				fileStream = File.Open(filePath, (FileMode)3);
				if (fileStream != null)
				{
					goto __obf_state_5_0;
				}
				return -1;
			__obf_state_5_default:
				if (!File.Exists(filePath))
				{
					return -1;
				}
				goto __obf_state_5_2;
			__obf_state_5_0:
				_fileIndex2FileStream[(short)fileIndex] = fileStream;
				return ExprUtility.Multiply((-1691519837), (0));


		}

		public void CopyFile(short fileIndex, string sourcePath, string targetPath)
		{
			File.Copy(sourcePath, targetPath);
		}

		public void CloseFile(int fileIndex)
		{
			int num = 0;
			FileStream value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value.Close();
					_fileIndex2FileStream.Remove((short)fileIndex);
					return;
				}
				if (_fileIndex2FileStream.TryGetValue((short)fileIndex, out value))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public byte[] LoadFromFile(short fileIndex, long position, int length)
		{
			int num = 4;
			byte[] value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((value.Length >= length) ? 0 : 3);
					break;
				case 2:
					value = new byte[8000];
					_temp[Thread.CurrentThread.ManagedThreadId] = value;
					goto IL_002d;
				default:
					if (!_temp.TryGetValue(Thread.CurrentThread.ManagedThreadId, out value))
					{
						num = 2;
						break;
					}
					goto IL_002d;
				case 3:
					value = new byte[ExprUtility.Multiply((value.Length), (2))];
					_temp[Thread.CurrentThread.ManagedThreadId] = value;
					goto IL_002d;
				case 0:
					{
						FileStream fileStream = _fileIndex2FileStream[fileIndex];
						fileStream.Seek(position, (SeekOrigin)(0));
						fileStream.Read(value, 0, length);
						return value;
					}
					IL_002d:
					num = 1;
					break;
				}
			}
		}

		public byte[] LoadAllBytes(short fileIndex)
		{
			FileStream fileStream = _fileIndex2FileStream[fileIndex];
			fileStream.Seek(0, (SeekOrigin)(0));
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
			fileStream.Seek(0, (SeekOrigin)(0));
			fileStream.Read(buffer, 0, length);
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
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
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
	}
}
